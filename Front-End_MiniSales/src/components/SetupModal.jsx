import React, { useState } from "react";
import { connectDatabase } from "../api";

export default function SetupModal({ onSuccess }) {
  const [form, setForm] = useState({
    server: "",
    username: "",
    password: "",
    useTrustedConnection: false,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setForm((prev) => ({
      ...prev,
      [name]: type === "checkbox" ? checked : value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");

    if (!form.server.trim()) {
      setError("Server address is required");
      return;
    }
    if (
      !form.useTrustedConnection &&
      (!form.username.trim() || !form.password.trim())
    ) {
      setError(
        "Username and password are required when not using Windows Authentication",
      );
      return;
    }

    setLoading(true);
    try {
      await connectDatabase(form);
      onSuccess();
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay">
      <div className="modal">
        <div className="modal-header">
          <div className="modal-icon">🗄️</div>
          <h2>Database Setup</h2>
          <p>
            Connect to your SQL Server to get started. The database will be
            created automatically.
          </p>
        </div>

        {error && <div className="alert alert-error">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>SQL Server Address</label>
            <input
              type="text"
              name="server"
              value={form.server}
              onChange={handleChange}
              placeholder="e.g., localhost, .\SQLEXPRESS, 192.168.1.100"
            />
          </div>

          <div className="form-group">
            <div className="checkbox-group">
              <input
                type="checkbox"
                name="useTrustedConnection"
                checked={form.useTrustedConnection}
                onChange={handleChange}
                id="trustedConn"
              />
              <label htmlFor="trustedConn" style={{ marginBottom: 0 }}>
                Use Windows Authentication (Trusted Connection)
              </label>
            </div>
          </div>

          {!form.useTrustedConnection && (
            <>
              <div className="form-group">
                <label>Username</label>
                <input
                  type="text"
                  name="username"
                  value={form.username}
                  onChange={handleChange}
                  placeholder="SQL Server username"
                />
              </div>
              <div className="form-group">
                <label>Password</label>
                <input
                  type="password"
                  name="password"
                  value={form.password}
                  onChange={handleChange}
                  placeholder="SQL Server password"
                />
              </div>
            </>
          )}

          <button
            type="submit"
            className="btn btn-primary btn-block"
            disabled={loading}
          >
            {loading ? "Connecting..." : "Connect & Initialize Database"}
          </button>
        </form>

        <p
          style={{
            textAlign: "center",
            marginTop: "16px",
            fontSize: "0.8rem",
            color: "#b2bec3",
          }}
        >
          Database: MiniSalesOrderApp_Products
        </p>
      </div>
    </div>
  );
}
