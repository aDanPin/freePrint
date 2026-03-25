import { BrowserRouter, Routes, Route } from 'react-router-dom'
import { ToastProvider } from './components/Toast'
import Layout from './components/Layout'
import Home from './pages/Home'
import MyPrinters from './pages/MyPrinters'
import MyOrders from './pages/MyOrders'
import './App.css'

export default function App() {
  return (
    <ToastProvider>
      <BrowserRouter>
        <Routes>
          <Route element={<Layout />}>
            <Route index element={<Home />} />
            <Route path="my-printers" element={<MyPrinters />} />
            <Route path="my-orders" element={<MyOrders />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </ToastProvider>
  )
}
