import { useEffect, useState } from 'react'
import { api, type Order } from '../api'
import StatusBadge from '../components/StatusBadge'

export default function MyOrders() {
  const [orders, setOrders] = useState<Order[]>([])

  const load = () => api.getMyOrders().then(setOrders)
  useEffect(() => { load() }, [])

  const handleDelete = async (id: number) => {
    if (!confirm('Delete this order?')) return
    await api.deleteOrder(id)
    load()
  }

  return (
    <div className="page">
      <h1>My Orders</h1>

      {orders.length === 0 ? (
        <p className="muted">You have no orders yet.</p>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Id</th>
              <th>Description</th>
              <th>File</th>
              <th>Status</th>
              <th>Created</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {orders.map(o => (
              <tr key={o.id}>
                <td>{o.id}</td>
                <td>{o.description}</td>
                <td>{o.filetoprint && <a href={`/api/orders/${o.id}/file`} target="_blank" rel="noreferrer">View</a>}</td>
                <td><StatusBadge status={o.status} /></td>
                <td>{o.created}</td>
                <td>
                  <button className="btn btn-danger btn-sm" onClick={() => handleDelete(o.id)}>Delete</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  )
}
