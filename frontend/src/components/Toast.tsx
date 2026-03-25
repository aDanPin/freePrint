import { createContext, useContext, useState, useCallback, type ReactNode } from 'react'

type ToastType = 'success' | 'error'

interface Toast {
  id: number
  text: string
  type: ToastType
}

interface ToastCtx {
  success: (text: string, seconds?: number) => void
  error: (text: string, seconds?: number) => void
}

const Ctx = createContext<ToastCtx>({ success: () => {}, error: () => {} })

export const useToast = () => useContext(Ctx)

let nextId = 0

export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([])

  const add = useCallback((text: string, type: ToastType, seconds = 3) => {
    const id = ++nextId
    setToasts(t => [...t, { id, text, type }])
    setTimeout(() => setToasts(t => t.filter(x => x.id !== id)), seconds * 1000)
  }, [])

  const success = useCallback((text: string, seconds?: number) => add(text, 'success', seconds), [add])
  const error = useCallback((text: string, seconds?: number) => add(text, 'error', seconds), [add])

  return (
    <Ctx.Provider value={{ success, error }}>
      {children}
      <div className="toast-container">
        {toasts.map(t => (
          <div key={t.id} className={`toast toast-${t.type}`}>{t.text}</div>
        ))}
      </div>
    </Ctx.Provider>
  )
}
