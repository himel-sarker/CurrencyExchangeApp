import { Routes, Route, Navigate } from "react-router-dom";
import Public from "./pages/Public";
import Login from "./pages/Login";
import Converter from "./pages/Converter";

function RequireAuth({ children }) {
  const token = localStorage.getItem("token");
  return token ? children : <Navigate to="/login" replace />;
}

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<Public />} />
      <Route path="/login" element={<Login />} />
      <Route
        path="/converter"
        element={
          <RequireAuth>
            <Converter />
          </RequireAuth>
        }
      />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}