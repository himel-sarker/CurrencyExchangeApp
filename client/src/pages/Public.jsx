import { Link } from "react-router-dom";

export default function Public() {
  return (
    <div className="page-container">
      <div className="card">
        <h1>💱 Currency Exchange App</h1>
        <p>Welcome! Login to access the currency converter.</p>
        <br />
        <Link to="/converter" className="btn btn-primary">
          Go to Converter →
        </Link>
      </div>
    </div>
  );
}