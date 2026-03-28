import { useEffect, useState } from 'react'
import { api, type Printer, type AuthUser } from '../api'
import PrinterCard, { ALLOWED_EXT } from '../components/PrinterCard'
import PrinterMap from '../components/PrinterMap'
import { useToast } from '../components/Toast'

export default function Home() {
  const [printers, setPrinters] = useState<Printer[]>([])
  const [user, setUser] = useState<AuthUser | null>(null)
  const [expandedId, setExpandedId] = useState<number | null>(null)
  const toast = useToast()

  useEffect(() => {
    api.getPrinters().then(setPrinters)
    api.getMe().then(setUser).catch(() => {})
  }, [])

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>, printerId: number) => {
    e.preventDefault()
    const form = new FormData(e.currentTarget)
    const file = form.get('file') as File | null
    if (!file || !file.name) return toast.error('File is required.')
    const ext = file.name.split('.').pop()?.toLowerCase() ?? ''
    if (!ALLOWED_EXT.includes(ext)) return toast.error(`Allowed formats: ${ALLOWED_EXT.join(', ')}`)
    form.set('printerId', String(printerId))
    try {
      await api.createOrder(form)
      setExpandedId(null)
      toast.success('Order created')
    } catch {
      toast.error('Failed to create order')
    }
  }

  const authenticated = user?.authenticated

  return (
    <div className="page">
      <h1>Printers</h1>
      <div className="split-layout">
        <div className="list-col">
          {printers.map(p => (
            <PrinterCard
              key={p.id}
              printer={p}
              authenticated={!!authenticated}
              expanded={expandedId === p.id}
              onToggleExpand={() => setExpandedId(expandedId === p.id ? null : p.id)}
              onSubmit={handleSubmit}
            />
          ))}
        </div>
        <div className="map-col">
          <PrinterMap printers={printers} />
        </div>
      </div>
    </div>
  )
}
