import { useEffect, useState } from 'react'
import { api, type Printer, type Order, STATUS_MAP } from '../api'
import PrinterMap from '../components/PrinterMap'
import { useToast } from '../components/Toast'

export default function MyPrinters() {
  const [printers, setPrinters] = useState<Printer[]>([])
  const [ordersMap, setOrdersMap] = useState<Record<number, Order[]>>({})
  const [openId, setOpenId] = useState<number | null>(null)
  const [loc, setLoc] = useState<{ lat: number; lng: number } | null>(null)
  const toast = useToast()

  const load = () => api.getMyPrinters().then(setPrinters)
  useEffect(() => { load() }, [])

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
          <form onSubmit={handleAdd} className="add-form">
            <input name="name" placeholder="Printer name" required className="input-sm" />
            <textarea name="description" placeholder="Description (optional)" rows={2} className="input-sm" />
            <small className="muted">
              {loc ? `Location: ${loc.lat.toFixed(5)}, ${loc.lng.toFixed(5)}` : 'Click the map to set location'}
            </small>
            <button type="submit" className="btn btn-sm">Add Printer</button>
          </form>

          {printers.length === 0 && <p className="muted">You have no printers yet.</p>}

          {printers.map(p => (
            <div key={p.id} className="card">
              <div className="card-row">
                <strong>{p.name.length > 130 ? p.name.slice(0, 130) + '…' : p.name}</strong>
                <div className="btn-group">
                  <button className="btn btn-outline btn-sm" onClick={() => toggleOrders(p.id)}>Orders</button>
                  <button className="btn btn-danger btn-sm" onClick={() => handleDelete(p.id)}>Delete</button>
                </div>
              </div>
              {p.description && <small className="muted">{p.description.length > 300 ? p.description.slice(0, 300) + '…' : p.description}</small>}

              {openId === p.id && (
                <div className="orders-panel">
                  {(!ordersMap[p.id] || ordersMap[p.id].length === 0) ? (
                    <small className="muted">No orders</small>
                  ) : (
                    ordersMap[p.id].map(o => (
                      <div key={o.id} className="order-card">
                        <div className="order-card-header">
                          <span className="order-id">#{o.id}</span>
                          <span className="muted">{o.created}</span>
                          <select
                            value={o.status}
                            onChange={e => updateStatus(o.id, Number(e.target.value), p.id)}
                            className="select-sm"
                          >
                            {Object.entries(STATUS_MAP).map(([k, v]) => (
                              <option key={k} value={k}>{v.text}</option>
                            ))}
                          </select>
                        </div>
                        {o.filetoprint && (
                          <div className="order-card-actions">
                            <a href={`/api/orders/${o.id}/file`} download={`${o.id}_${p.name}${o.filetoprint.substring(o.filetoprint.lastIndexOf('.'))}`} className="btn btn-outline btn-sm">Download</a>
                          </div>
                        )}
                        <div className="order-card-desc">
                          {o.description ?? '—'}
                        </div>
                      </div>
                    ))
                  )}
                </div>
              )}
            </div>
          ))}
        </div>
        <div className="map-col">
          <PrinterMap printers={printers} onClick={(lat, lng) => setLoc({ lat, lng })} />
        </div>
      </div>
    </div>
  )
}
