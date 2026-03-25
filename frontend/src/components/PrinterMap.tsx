import { useEffect, useRef } from 'react'
import L from 'leaflet'
import 'leaflet/dist/leaflet.css'
import type { Printer } from '../api'

// Fix default marker icons
import markerIcon2x from 'leaflet/dist/images/marker-icon-2x.png'
import markerIcon from 'leaflet/dist/images/marker-icon.png'
import markerShadow from 'leaflet/dist/images/marker-shadow.png'

delete (L.Icon.Default.prototype as any)._getIconUrl
L.Icon.Default.mergeOptions({
  iconRetinaUrl: markerIcon2x,
  iconUrl: markerIcon,
  shadowUrl: markerShadow,
})

interface Props {
  printers: Printer[]
  onClick?: (lat: number, lng: number) => void
}

export default function PrinterMap({ printers, onClick }: Props) {
  const ref = useRef<HTMLDivElement>(null)
  const mapRef = useRef<L.Map | null>(null)
  const clickMarkerRef = useRef<L.Marker | null>(null)

  useEffect(() => {
    if (!ref.current || mapRef.current) return
    mapRef.current = L.map(ref.current, { attributionControl: false }).setView([-34.9011, -56.1645], 13)
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap',
    }).addTo(mapRef.current)

    if (onClick) {
      mapRef.current.on('click', (e: L.LeafletMouseEvent) => {
        if (clickMarkerRef.current) mapRef.current!.removeLayer(clickMarkerRef.current)
        clickMarkerRef.current = L.marker(e.latlng).addTo(mapRef.current!)
        onClick(e.latlng.lat, e.latlng.lng)
      })
    }
  }, [])

  useEffect(() => {
    const map = mapRef.current
    if (!map) return

    map.eachLayer(l => { if (l instanceof L.Marker && l !== clickMarkerRef.current) map.removeLayer(l) })

    const bounds: L.LatLngTuple[] = []
    printers.forEach(p => {
      L.marker([p.lat, p.lng]).addTo(map).bindPopup(p.name)
      bounds.push([p.lat, p.lng])
    })
    if (bounds.length) map.fitBounds(bounds, { padding: [30, 30] })
  }, [printers])

  return <div ref={ref} style={{ height: 500, borderRadius: 8 }} />
}
