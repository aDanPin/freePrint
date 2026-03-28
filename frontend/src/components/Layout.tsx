import { Link, Outlet } from 'react-router-dom'
import { useEffect, useState } from 'react'
import { api, type AuthUser } from '../api'

export default function Layout() {
  const [user, setUser] = useState<AuthUser | null>(null)

  useEffect(() => {
    api.getMe().then(setUser).catch(() => {})
  }, [])

  return (
    <div className="app-container">
      <header className="navbar">
        <Link to="/" className="brand">
          <img src="/logo.png" alt="TDPHUB Uruguay" width="28" height="28" />
          TDPHUB Uruguay
        </Link>
        <nav className="nav-links">
          <Link to="/">Home</Link>
          <Link to="/my-printers">My Printers</Link>
          <Link to="/my-orders">My Orders</Link>
        </nav>
        <div className="auth-area">
          {user?.authenticated ? (
            <>
              <span className="user-name">{user.name}</span>
              <a href="/api/auth/logout" className="login-link">Logout</a>
            </>
          ) : (
            <a href="/api/auth/login" className="login-link">Login</a>
          )}
        </div>
      </header>
      <main className="main-content">
        <Outlet />
      </main>
    </div>
  )
}
