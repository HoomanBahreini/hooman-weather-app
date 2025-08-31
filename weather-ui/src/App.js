import React, { useState } from "react";
import { getWeather } from "./api";

export default function App() {
  const [lat, setLat] = useState("-41.2865");   // Wellington default
  const [lon, setLon] = useState("174.7762");
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(false);
  const [err, setErr] = useState(null);

  async function onSubmit(e) {
    e.preventDefault();
    setErr(null);
    setData(null);

    if (!lat.trim() || !lon.trim()) {
      setErr("Latitude and longitude are required.");
      return;
    }

    if (latNum < -90 || latNum > 90) {
     setErr("Latitude must be between -90 and 90.");
      return;
    }

    if (lonNum < -180 || lonNum > 180) {
      setErr("Longitude must be between -180 and 180.");
      return;
    }

    const latNum = Number(lat), lonNum = Number(lon);
    if (Number.isNaN(latNum) || Number.isNaN(lonNum)) {
      setErr("Please enter valid numbers for latitude and longitude.");
      return;
    }

    setLoading(true);
    try {
      const result = await getWeather(latNum, lonNum);
      setData(result);
    } catch (ex) {
      setErr(ex.message || "Failed to fetch weather.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div style={{ maxWidth: 720, margin: "2rem auto", padding: "1rem" }}>
      <h1>Datatorque Weather</h1>

      <form onSubmit={onSubmit} style={{ display: "grid", gap: ".75rem" }}>
        <label>
          Latitude
          <input value={lat} onChange={e => setLat(e.target.value)} inputMode="decimal" />
        </label>
        <label>
          Longitude
          <input value={lon} onChange={e => setLon(e.target.value)} inputMode="decimal" />
        </label>
        <button type="submit" disabled={loading}>
          {loading ? "Fetching..." : "Get Weather"}
        </button>
      </form>

      {err && <div style={{ color: "crimson", marginTop: ".75rem" }}>{err}</div>}

      {data && (
        <div style={{ border: "1px solid #e5e7eb", borderRadius: 8, padding: "1rem", marginTop: ".75rem" }}>
          <div><strong>Condition:</strong> {data.condition}</div>
          <div><strong>Temperature:</strong> {Number(data.temperatureCelsius).toFixed(1)} °C</div>
          <div><strong>Wind:</strong> {Number(data.windSpeedKph).toFixed(1)} km/h</div>
          {data.recommendation && <div><strong>Recommendation:</strong> {data.recommendation}</div>}
        </div>
      )}
    </div>
  );
}