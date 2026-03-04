import { useEffect, useState } from 'react'
import { api, type Printer } from '../api'
import PrinterMap from '../components/PrinterMap'

export default function Home() {
  const [printers, setPrinters] = useState<Printer[]>([])
  const [expandedId, setExpandedId] = useState<number | null>(null)

  useEffect(() => { api.getPrinters().then(setPrinters) }, [])

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>, printerId: number) => {
    e.preventDefault()
    const form = new FormData(e.currentTarget)
    form.set('printerId', String(printerId))
    await api.createOrder(form)
    e.currentTarget.reset()
    setExpandedId(null)
  }

  return (
    <div className="page">
      <h1>Printers</h1>
      <div className="split-layout">
        <div className="list-col">
          {printers.map(p => (
            <div key={p.id} className="card">
              <div className="card-row">
                <strong>{p.name}</strong>
                <button className="btn btn-sm" onClick={() => setExpandedId(expandedId === p.id ? null : p.id)}>
                  Add Order
                </button>
              </div>
              {p.description && <small className="muted">{p.description}</small>}
              {expandedId === p.id && (
                <form onSubmit={e => handleSubmit(e, p.id)} className="order-form">
                  <input name="description" placeholder="Description" className="input-sm" />
                  <input name="file" type="file" className="input-sm" />
                  <button type="submit" className="btn btn-success btn-sm">Submit</button>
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
