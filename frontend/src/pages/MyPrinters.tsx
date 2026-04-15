import { useEffect, useRef, useState } from 'react'
import { api, type Printer, type Order, type AuthUser } from '../api'
import MyPrinterCard from '../components/MyPrinterCard'
import PrinterMap from '../components/PrinterMap'
import { useToast } from '../components/Toast'

export default function MyPrinters() {
  const [printers, setPrinters] = useState<Printer[]>([])
  const [ordersMap, setOrdersMap] = useState<Record<number, Order[]>>({})
  const [openId, setOpenId] = useState<number | null>(null)
  const [loc, setLoc] = useState<{ lat: number; lng: number } | null>(null)
  const [user, setUser] = useState<AuthUser | null>(null)
  const formRef = useRef<HTMLFormElement>(null)
  const toast = useToast()
  const authenticated = !!user?.authenticated

  const load = () => api.getMyPrinters().then(setPrinters)
  useEffect(() => {
    api.getMe()
      .then(u => {
        setUser(u)
        if (u.authenticated) return load()
      })
      .catch(() => {})
  }, [])

  const handleAddPrinterClick = () => {
    if (authenticated) formRef.current?.requestSubmit()
    else window.location.href = '/api/auth/login'
  }

  const handleAdd = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault()
    const form = e.currentTarget
    const fd = new FormData(form)
    if (loc) { fd.set('lat', String(loc.lat)); fd.set('lng', String(loc.lng)) }
    try {
      await api.addPrinter(fd)
      form.reset()
      setLoc(null)
      await load()
      toast.success('Printer has been created')
    } catch { toast.error('Failed to add printer') }
  }

  const handleDelete = async (id: number) => {
    if (!confirm('Delete this printer?')) return
    try {
      await api.deletePrinter(id)
      await load()
      toast.success('Printer has been deleted')
    } catch { toast.error('Failed to delete printer') }
  }

  const toggleOrders = async (id: number) => {
    if (openId === id) { setOpenId(null); return }
    const orders = await api.getPrinterOrders(id)
    setOrdersMap(m => ({ ...m, [id]: orders }))
    setOpenId(id)
  }

  const updateStatus = async (orderId: number, status: number, printerId: number) => {
    await api.updateOrderStatus(orderId, status)
    const orders = await api.getPrinterOrders(printerId)
    setOrdersMap(m => ({ ...m, [printerId]: orders }))
  }

  return (
    <div className="page">
      <h1>My Printers</h1>
      <div className="split-layout">
        <div className="list-col">
          <form ref={formRef} onSubmit={handleAdd} className="add-form">
            <input name="name" placeholder="Printer name" required className="input-sm" />
            <textarea name="description" placeholder="Description (optional)" rows={2} className="input-sm" />
            <small className="muted">
              {loc ? `Location: ${loc.lat.toFixed(5)}, ${loc.lng.toFixed(5)}` : 'Click the map to set location'}
            </small>
            <button type="button" className="btn btn-sm" onClick={handleAddPrinterClick}>Add Printer</button>
          </form>

          {printers.length === 0 && <p className="muted">You have no printers yet.</p>}

          {printers.map(p => (
            <MyPrinterCard
              key={p.id}
              printer={p}
              orders={ordersMap[p.id]}
              ordersOpen={openId === p.id}
              onToggleOrders={() => toggleOrders(p.id)}
              onDelete={() => handleDelete(p.id)}
              onUpdateStatus={(orderId, status) => updateStatus(orderId, status, p.id)}
            />
          ))}
        </div>
        <div className="map-col">
          <PrinterMap printers={printers} onClick={(lat, lng) => setLoc({ lat, lng })} />
        </div>
      </div>
    </div>
  )
}
