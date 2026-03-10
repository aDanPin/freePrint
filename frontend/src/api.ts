export interface Printer {
  id: number
  name: string
  description?: string
  status: number
  lat: number
  lng: number
  createdAt: string
}

export interface Order {
  id: number
  description?: string
  fileToPrint?: string
  status: number
  printerId: number
  created: string
}

export interface AuthUser {
  authenticated: boolean
  name?: string
  id?: string
}

export const STATUS_MAP: Record<number, { text: string; color: string }> = {
  0: { text: 'Created', color: '#28a745' },
  1: { text: 'Completed', color: '#007bff' },
  2: { text: 'Canceled', color: '#dc3545' },
}

const json = (r: Response) => {
  if (!r.ok) throw new Error(`HTTP ${r.status}`)
  return r.json()
}

export const api = {
  getPrinters: (): Promise<Printer[]> => fetch('/api/printers').then(json),

  createOrder: (data: FormData) =>
    fetch('/api/orders', { method: 'POST', body: data }),

  getMyPrinters: (): Promise<Printer[]> => fetch('/api/my/printers/getmine').then(json),

  addPrinter: (data: FormData) =>
    fetch('/api/my/printers', { method: 'POST', body: data }),

  deletePrinter: (id: number) =>
    fetch(`/api/my/printers/${id}`, { method: 'DELETE' }),

  getPrinterOrders: (id: number): Promise<Order[]> =>
    fetch(`/api/my/printers/${id}/orders`).then(json),

  updateOrderStatus: (id: number, status: number) =>
    fetch(`/api/my/printers/orders/${id}/status`, {
      method: 'PUT',
      body: new URLSearchParams({ status: String(status) }),
    }),

  getMyOrders: (): Promise<Order[]> => fetch('/api/my/orders/getmine').then(json),

  deleteOrder: (id: number) =>
    fetch(`/api/my/orders/${id}`, { method: 'DELETE' }),

  getMe: (): Promise<AuthUser> => fetch('/api/auth/me').then(json),
}
