import React, { useState, useEffect } from "react";
import { getDashboard } from "../api";

export default function Dashboard() {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    getDashboard()
      .then(setData)
      .catch(console.error)
      .finally(() => setLoading(false));
  }, []);

  if (loading)
    return (
      <div
        className="loading-screen"
        style={{ background: "transparent", color: "var(--text)" }}
      >
        <div
          className="spinner"
          style={{ borderTopColor: "var(--primary)" }}
        ></div>
      </div>
    );

  if (!data)
    return (
      <div className="alert alert-error">Failed to load dashboard data.</div>
    );

  const stats = [
    { label: "Total Orders", value: data.totalOrders },
    { label: "Pending", value: data.pendingOrders },
    { label: "Processing", value: data.processingOrders },
    { label: "Shipped", value: data.shippedOrders },
    { label: "Products", value: data.totalProducts },
    {
      label: "Revenue",
      value: `$${data.totalRevenue.toLocaleString("en-US", { minimumFractionDigits: 2 })}`,
    },
  ];

  return (
    <div>
      <div className="page-header">
        <h1>Dashboard</h1>
        <p>Overview of your sales operations</p>
      </div>

      <div className="dashboard-grid">
        {stats.map((stat, i) => (
          <div key={i} className="stat-card">
            <div className="stat-label">{stat.label}</div>
            <div className="stat-value">{stat.value}</div>
          </div>
        ))}
      </div>
    </div>
  );
}
