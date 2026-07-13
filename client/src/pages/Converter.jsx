import { useState, useEffect } from "react";
import api from "../api";

export default function Converter() {
  const [currencies, setCurrencies] = useState([]);
  const [from, setFrom] = useState("USD");
  const [to, setTo] = useState("EUR");
  const [amount, setAmount] = useState(100);
  const [result, setResult] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [history, setHistory] = useState([]);

  useEffect(() => {
    const fetchCurrencies = async () => {
      try {
        const res = await api.get("/currency/currencies");
        setCurrencies(res.data);
      } catch {
        setError("Could not load currency list.");
      }
    };
    fetchCurrencies();
  }, []);

  const handleConvert = async (e) => {
    e.preventDefault();
    setError("");
    setResult(null);
    setLoading(true);

    try {
      const res = await api.get("/currency/convert", {
        params: { from, to, amount }
      });
      setResult(res.data);
      setHistory(prev => [res.data, ...prev].slice(0, 5));
    } catch (err) {
      const msg = err.response?.data?.error || "Conversion failed.";
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleSwap = () => {
    setFrom(to);
    setTo(from);
  };

  const handleLogout = () => {
    localStorage.removeItem("token");
    window.location.href = "/login";
  };

  return (
    <div className="page-container">
      <div className="card">
        <div className="header-flex">
          <h1>💱 Converter</h1>
          <button onClick={handleLogout} className="btn btn-danger">Logout</button>
        </div>

        {error && <div className="error-msg">{error}</div>}

        <form onSubmit={handleConvert}>
          <div className="converter-row">
            <div className="form-group">
              <label>From</label>
              <select value={from} onChange={(e) => setFrom(e.target.value)}>
                {currencies.map((c) => <option key={c} value={c}>{c}</option>)}
              </select>
            </div>

            <button type="button" onClick={handleSwap} className="btn-swap">⇄</button>

            <div className="form-group">
              <label>To</label>
              <select value={to} onChange={(e) => setTo(e.target.value)}>
                {currencies.map((c) => <option key={c} value={c}>{c}</option>)}
              </select>
            </div>
          </div>

          <div className="form-group">
            <label>Amount</label>
            <input 
              type="number" 
              min="0.01" 
              step="0.01"
              value={amount} 
              onChange={(e) => setAmount(e.target.value)} 
              required 
            />
          </div>

          <button type="submit" disabled={loading} className="btn btn-primary">
            {loading ? "Converting..." : "Convert"}
          </button>
        </form>

        {result && (
          <div className="result-box">
            <h2>✅ Result</h2>
            <p className="result-amount">{result.amount} {result.from} = <strong>{result.converted} {result.to}</strong></p>
            <p className="result-rate">Rate: 1 {result.from} = {result.rate} {result.to}</p>
            <p className="result-date">Date: {new Date(result.date).toLocaleDateString()}</p>
          </div>
        )}

        {history.length > 0 && (
          <div className="history-box">
            <h3>📜 Recent Conversions</h3>
            {history.map((h, i) => (
              <div key={i} className="history-item">
                {h.amount} {h.from} → {h.converted} {h.to}
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}