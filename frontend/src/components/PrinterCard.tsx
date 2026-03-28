import type { FormEvent } from 'react'
import type { Printer } from '../api'

export const ALLOWED_EXT = ['stl', 'obj', '3mf', 'step', 'gcode', 'stp']

type Props = {
  printer: Printer
  authenticated: boolean
  expanded: boolean
  onToggleExpand: () => void
  onSubmit: (e: FormEvent<HTMLFormElement>, printerId: number) => void
}

export default function PrinterCard({ printer: p, authenticated, expanded, onToggleExpand, onSubmit }: Props) {
  const accept = ALLOWED_EXT.map(e => '.' + e).join(',')
  const handleAddOrder = () => {
    if (authenticated) onToggleExpand()
    else window.location.href = '/api/auth/login'
  }
  return (
    <div className="card">
      <div className="card-row">
        <strong>{p.name.length > 130 ? p.name.slice(0, 130) + '…' : p.name}</strong>
        <button type="button" className="btn btn-sm" onClick={handleAddOrder}>
          Add Order
        </button>
      </div>
      {p.description && <small className="muted">{p.description.length > 300 ? p.description.slice(0, 300) + '…' : p.description}</small>}
      {expanded && (
        <form onSubmit={e => onSubmit(e, p.id)} className="order-form">
          <div className="form-row">
            <input name="file" type="file" accept={accept} className="input-sm" required />
            <button type="submit" className="btn btn-success btn-sm" style={{ marginLeft: 'auto' }}>Submit</button>
          </div>
          <div className="form-row">
            <textarea name="description" placeholder="Description" className="input-sm" rows={5} style={{ width: '100%' }} />
          </div>
        </form>
      )}
    </div>
  )
}
