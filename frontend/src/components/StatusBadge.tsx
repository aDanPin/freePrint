import { STATUS_MAP } from '../api'

export default function StatusBadge({ status }: { status: number }) {
  const s = STATUS_MAP[status] ?? { text: 'Unknown', color: '#6c757d' }
  return (
    <span style={{ background: s.color, color: '#fff', padding: '2px 8px', borderRadius: 4, fontSize: '0.85em' }}>
      {s.text}
    </span>
  )
}
