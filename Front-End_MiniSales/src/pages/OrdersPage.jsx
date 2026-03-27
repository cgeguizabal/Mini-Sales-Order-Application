import React, { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { getOrders } from "../api";

const statusFilters = [
  "All",
  "Pending",
  "Processing",
  "Shipped",
  "Invoiced",
  "Completed",
  "Cancelled",
];

export default function OrdersPage() {
  const [orders, setOrders] = useState([]);
  const [filter, setFilter] = useState("All");
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    loadOrders();
  }, [filter]);

  const loadOrders = async () => {
    setLoading(true);
    try {
      const data = await getOrders(filter === "All" ? null : filter);
      setOrders(data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <div className="page-header flex-between">
        <div>
          <h1>Orders</h1>
          <p>Manage and track all sales orders</p>
        </div>
        <button
          className="btn btn-primary"
          onClick={() => navigate("/orders/new")}
        >
          + New Order
        </button>
      </div>

      <div className="category-filter">
        {statusFilters.map((s) => (
          <button
            key={s}
            className={`category-chip ${filter === s ? "active" : ""}`}
            onClick={() => setFilter(s)}
          >
            {s}
          </button>
        ))}
      </div>

      {loading ? (
        <div className="text-center mt-3">
          <div
            className="spinner"
            style={{ borderTopColor: "var(--primary)", margin: "0 auto" }}
          ></div>
        </div>
      ) : orders.length === 0 ? (
        <div className="empty-state">
          <div className="empty-icon">📦</div>
          <h3>No orders found</h3>
          <p>Create your first order to get started</p>
        </div>
      ) : (
        <div className="table-container">
          <table>
            <thead>
              <tr>
                <th>Order #</th>
                <th>Customer</th>
                <th>Date</th>
                <th>Items</th>
                <th>Total</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {orders.map((order) => (
                <tr
                  key={order.id}
                  className="clickable-row"
                  onClick={() => navigate(`/orders/${order.id}`)}
                >
                  <td>
                    <strong>{order.orderNumber}</strong>
                  </td>
                  <td>{order.customerName}</td>
                  <td>{new Date(order.orderDate).toLocaleDateString()}</td>
                  <td>
                    {order.items.length} item
                    {order.items.length !== 1 ? "s" : ""}
                  </td>
                  <td>
                    <strong>${order.total.toFixed(2)}</strong>
                  </td>
                  <td>
                    <span
                      className={`badge badge-${order.status.toLowerCase()}`}
                    >
                      {order.status}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
