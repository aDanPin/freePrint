import { STATUS_MAP, type Order, type Printer } from '../api'

type Props = {
  printer: Printer
  orders: Order[] | undefined
  ordersOpen: boolean
  onToggleOrders: () => void
  onDelete: () => void
  onUpdateStatus: (orderId: number, status: number) => void
}

export default function MyPrinterCard({
  printer: p,
  orders,
  ordersOpen,
  onToggleOrders,
  onDelete,
  onUpdateStatus,
}: Props) {
  return (
    <div className="card">
      <div className="card-row">
        <strong>{p.name.length > 130 ? p.name.slice(0, 130) + '…' : p.name}</strong>
        <div className="btn-group">
          <button type="button" className="btn btn-outline btn-sm" onClick={onToggleOrders}>Orders</button>
          <button type="button" className="btn btn-danger btn-sm" onClick={onDelete}>Delete</button>
        </div>
      </div>
      {p.description && <small className="muted">{p.description.length > 300 ? p.description.slice(0, 300) + '…' : p.description}</small>}

      {ordersOpen && (
        <div className="orders-panel">
          {(!orders || orders.length === 0) ? (
            <small className="muted">No orders</small>
          ) : (
            orders.map(o => (
              <div key={o.id} className="order-card">
                <div className="order-card-header">
                  <span className="order-id">#{o.id}</span>
                  <span className="muted">{o.created}</span>
                  <select
                    value={o.status}
                    onChange={e => onUpdateStatus(o.id, Number(e.target.value))}
                    className="select-sm"
                  >
                    {Object.entries(STATUS_MAP).map(([k, v]) => (
                      <option key={k} value={k}>{v.text}</option>
                    ))}
                  </select>
                </div>
                {o.filetoprint && (
                  <div className="order-card-actions">
                    <a
                      href={`/api/orders/${o.id}/file`}
                      download={`${o.id}_${p.name}${o.filetoprint.substring(o.filetoprint.lastIndexOf('.'))}`}
                      className="btn btn-outline btn-sm"
                    >
                      Download
                    </a>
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
  )
}
