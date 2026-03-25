import { useEffect, useState } from 'react'
import { api, type Printer, type AuthUser } from '../api'
import PrinterMap from '../components/PrinterMap'
import { useToast } from '../components/Toast'

const ALLOWED_EXT = ['stl', 'obj', '3mf', 'step', 'gcode', 'stp']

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
            <div key={p.id} className="card">
              <div className="card-row">
                <strong>{p.name.length > 130 ? p.name.slice(0, 130) + '…' : p.name}</strong>
                {authenticated && (
                  <button className="btn btn-sm" onClick={() => setExpandedId(expandedId === p.id ? null : p.id)}>
                    Add Order
                  </button>
                )}
              </div>
              {p.description && <small className="muted">{p.description.length > 300 ? p.description.slice(0, 300) + '…' : p.description}</small>}
              {expandedId === p.id && (
                <form onSubmit={e => handleSubmit(e, p.id)} className="order-form">
                  <div className="form-row">
                    <input name="file" type="file" accept={ALLOWED_EXT.map(e => '.' + e).join(',')} className="input-sm" required />
                    <button type="submit" className="btn btn-success btn-sm" style={{ marginLeft: 'auto' }}>Submit</button>
                  </div>
                  <div className="form-row">
                    <textarea name="description" placeholder="Description" className="input-sm" rows={5} style={{ width: '100%' }} />
                  </div>
                </form>
              )}
            </div>
          ))}
        </div>
        <div className="map-col">
          <PrinterMap printers={printers} />
        </div>
      </div>
    </div>
  )
}
