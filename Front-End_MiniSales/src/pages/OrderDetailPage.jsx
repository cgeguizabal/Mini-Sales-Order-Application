import React, { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import {
  getOrder,
  updateOrderStatus,
  addShipping,
  createInvoice,
  markInvoicePaid,
} from "../api";

export default function OrderDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [order, setOrder] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [actionLoading, setActionLoading] = useState(false);

  // Shipping form
  const [showShipping, setShowShipping] = useState(false);
  const [shippingForm, setShippingForm] = useState({
    carrier: "",
    trackingNumber: "",
    shippingAddress: "",
    city: "",
    state: "",
    zipCode: "",
    estimatedDelivery: "",
  });

  useEffect(() => {
    loadOrder();
  }, [id]);

  const loadOrder = async () => {
    try {
      const data = await getOrder(id);
      setOrder(data);
      // Prefill shipping from customer
      if (data && !data.shippingDetail) {
        setShippingForm((prev) => ({
          ...prev,
          shippingAddress: prev.shippingAddress || "",
          city: prev.city || "",
          state: prev.state || "",
          zipCode: prev.zipCode || "",
        }));
      }
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleStatusChange = async (newStatus) => {
    setActionLoading(true);
    try {
      const updated = await updateOrderStatus(id, {
        status: newStatus,
        changedBy: "User",
        notes: `Status changed to ${newStatus}`,
      });
      setOrder(updated);
    } catch (err) {
      setError(err.message);
    } finally {
      setActionLoading(false);
    }
  };

  const handleShipping = async (e) => {
    e.preventDefault();
    setActionLoading(true);
    try {
      const payload = {
        ...shippingForm,
        estimatedDelivery: shippingForm.estimatedDelivery || null,
      };
      const updated = await addShipping(id, payload);
      setOrder(updated);
      setShowShipping(false);
    } catch (err) {
      setError(err.message);
    } finally {
      setActionLoading(false);
    }
  };

  const handleInvoice = async () => {
    setActionLoading(true);
    try {
      const updated = await createInvoice(id, { dueDate: null });
      setOrder(updated);
    } catch (err) {
      setError(err.message);
    } finally {
      setActionLoading(false);
    }
  };

  const handleMarkPaid = async () => {
    setActionLoading(true);
    try {
      const updated = await markInvoicePaid(id);
      setOrder(updated);
    } catch (err) {
      setError(err.message);
    } finally {
      setActionLoading(false);
    }
  };

  if (loading)
    return (
      <div className="text-center mt-3">
        <div
          className="spinner"
          style={{ borderTopColor: "var(--primary)", margin: "0 auto" }}
        ></div>
      </div>
    );
  if (!order)
    return (
      <div className="alert alert-error">{error || "Order not found"}</div>
    );

  const getActions = () => {
    const actions = [];
    switch (order.status) {
      case "Pending":
        actions.push({
          label: "Start Processing",
          status: "Processing",
          className: "btn-primary",
        });
        actions.push({
          label: "Cancel Order",
          status: "Cancelled",
          className: "btn-outline",
        });
        break;
      case "Processing":
        actions.push({
          label: "Add Shipping & Ship",
          action: () => setShowShipping(true),
          className: "btn-secondary",
        });
        actions.push({
          label: "Cancel Order",
          status: "Cancelled",
          className: "btn-outline",
        });
        break;
      case "Shipped":
        actions.push({
          label: "Create Invoice",
          action: handleInvoice,
          className: "btn-accent",
        });
        break;
      case "Invoiced":
        actions.push({
          label: "Mark Completed",
          status: "Completed",
          className: "btn-secondary",
        });
        break;
    }
    return actions;
  };

  return (
    <div>
      <div className="page-header flex-between">
        <div>
          <h1>Order {order.orderNumber}</h1>
          <p>
            <span className={`badge badge-${order.status.toLowerCase()}`}>
              {order.status}
            </span>{" "}
            — {order.customerName} —{" "}
            {new Date(order.orderDate).toLocaleDateString()}
          </p>
        </div>
        <div className="btn-group">
          <button
            className="btn btn-outline btn-sm"
            onClick={() => navigate("/orders")}
          >
            ← Back
          </button>
          {getActions().map((action, i) => (
            <button
              key={i}
              className={`btn btn-sm ${action.className}`}
              disabled={actionLoading}
              onClick={() =>
                action.action
                  ? action.action()
                  : handleStatusChange(action.status)
              }
            >
              {action.label}
            </button>
          ))}
        </div>
      </div>

      {error && <div className="alert alert-error">{error}</div>}

      <div className="order-detail-grid">
        <div>
          {/* Order Items */}
          <div className="card mb-3">
            <div className="order-info-section">
              <h3>Order Items</h3>
              <table style={{ width: "100%" }}>
                <thead>
                  <tr>
                    <th>Product</th>
                    <th>Qty</th>
                    <th>Unit Price</th>
                    <th>Total</th>
                  </tr>
                </thead>
                <tbody>
                  {order.items.map((item) => (
                    <tr key={item.id}>
                      <td>{item.productName}</td>
                      <td>{item.quantity}</td>
                      <td>${item.unitPrice.toFixed(2)}</td>
                      <td>
                        <strong>${item.lineTotal.toFixed(2)}</strong>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
              <div className="order-summary">
                <div className="summary-row">
                  <span>Subtotal</span>
                  <span>${order.subTotal.toFixed(2)}</span>
                </div>
                <div className="summary-row">
                  <span>Tax (8%)</span>
                  <span>${order.tax.toFixed(2)}</span>
                </div>
                <div className="summary-row total">
                  <span>Total</span>
                  <span>${order.total.toFixed(2)}</span>
                </div>
              </div>
            </div>
          </div>

          {/* Shipping Detail */}
          {order.shippingDetail && (
            <div className="card mb-3">
              <div className="order-info-section">
                <h3>Shipping Details</h3>
                <div className="info-grid">
                  <div className="info-item">
                    <div className="info-label">Carrier</div>
                    <div className="info-value">
                      {order.shippingDetail.carrier}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Tracking #</div>
                    <div className="info-value">
                      {order.shippingDetail.trackingNumber}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Address</div>
                    <div className="info-value">
                      {order.shippingDetail.shippingAddress}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">City/State</div>
                    <div className="info-value">
                      {order.shippingDetail.city}, {order.shippingDetail.state}{" "}
                      {order.shippingDetail.zipCode}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Shipped Date</div>
                    <div className="info-value">
                      {order.shippingDetail.shippedDate
                        ? new Date(
                            order.shippingDetail.shippedDate,
                          ).toLocaleDateString()
                        : "N/A"}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Est. Delivery</div>
                    <div className="info-value">
                      {order.shippingDetail.estimatedDelivery
                        ? new Date(
                            order.shippingDetail.estimatedDelivery,
                          ).toLocaleDateString()
                        : "N/A"}
                    </div>
                  </div>
                </div>
              </div>
            </div>
          )}

          {/* Invoice */}
          {order.invoice && (
            <div className="card mb-3">
              <div className="order-info-section">
                <h3>Invoice</h3>
                <div className="info-grid">
                  <div className="info-item">
                    <div className="info-label">Invoice #</div>
                    <div className="info-value">
                      {order.invoice.invoiceNumber}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Date</div>
                    <div className="info-value">
                      {new Date(order.invoice.invoiceDate).toLocaleDateString()}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Due Date</div>
                    <div className="info-value">
                      {order.invoice.dueDate
                        ? new Date(order.invoice.dueDate).toLocaleDateString()
                        : "N/A"}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Total</div>
                    <div className="info-value">
                      ${order.invoice.total.toFixed(2)}
                    </div>
                  </div>
                  <div className="info-item">
                    <div className="info-label">Status</div>
                    <div className="info-value">
                      {order.invoice.isPaid ? "Paid" : "Unpaid"}
                    </div>
                  </div>
                  {order.invoice.paidDate && (
                    <div className="info-item">
                      <div className="info-label">Paid Date</div>
                      <div className="info-value">
                        {new Date(order.invoice.paidDate).toLocaleDateString()}
                      </div>
                    </div>
                  )}
                </div>
                {!order.invoice.isPaid && (
                  <div style={{ marginTop: "1rem" }}>
                    <button
                      className="btn btn-primary btn-sm"
                      disabled={actionLoading}
                      onClick={handleMarkPaid}
                    >
                      Mark as Paid
                    </button>
                  </div>
                )}
              </div>
            </div>
          )}

          {/* Shipping Form Modal */}
          {showShipping && (
            <div
              className="card mb-3"
              style={{ border: "2px solid var(--secondary)" }}
            >
              <div className="order-info-section">
                <h3>Add Shipping Details</h3>
                <form onSubmit={handleShipping}>
                  <div className="info-grid">
                    <div className="form-group">
                      <label>Carrier</label>
                      <input
                        type="text"
                        value={shippingForm.carrier}
                        onChange={(e) =>
                          setShippingForm((p) => ({
                            ...p,
                            carrier: e.target.value,
                          }))
                        }
                        placeholder="e.g., FedEx, UPS"
                        required
                      />
                    </div>
                    <div className="form-group">
                      <label>Tracking Number</label>
                      <input
                        type="text"
                        value={shippingForm.trackingNumber}
                        onChange={(e) =>
                          setShippingForm((p) => ({
                            ...p,
                            trackingNumber: e.target.value,
                          }))
                        }
                        placeholder="Tracking #"
                        required
                      />
                    </div>
                    <div className="form-group">
                      <label>Address</label>
                      <input
                        type="text"
                        value={shippingForm.shippingAddress}
                        onChange={(e) =>
                          setShippingForm((p) => ({
                            ...p,
                            shippingAddress: e.target.value,
                          }))
                        }
                        required
                      />
                    </div>
                    <div className="form-group">
                      <label>City</label>
                      <input
                        type="text"
                        value={shippingForm.city}
                        onChange={(e) =>
                          setShippingForm((p) => ({
                            ...p,
                            city: e.target.value,
                          }))
                        }
                        required
                      />
                    </div>
                    <div className="form-group">
                      <label>State</label>
                      <input
                        type="text"
                        value={shippingForm.state}
                        onChange={(e) =>
                          setShippingForm((p) => ({
                            ...p,
                            state: e.target.value,
                          }))
                        }
                        required
                      />
                    </div>
                    <div className="form-group">
                      <label>Zip Code</label>
                      <input
                        type="text"
                        value={shippingForm.zipCode}
                        onChange={(e) =>
                          setShippingForm((p) => ({
                            ...p,
                            zipCode: e.target.value,
                          }))
                        }
                        required
                      />
                    </div>
                    <div className="form-group">
                      <label>Est. Delivery Date</label>
                      <input
                        type="date"
                        value={shippingForm.estimatedDelivery}
                        onChange={(e) =>
                          setShippingForm((p) => ({
                            ...p,
                            estimatedDelivery: e.target.value,
                          }))
                        }
                      />
                    </div>
                  </div>
                  <div className="btn-group mt-2">
                    <button
                      type="submit"
                      className="btn btn-secondary btn-sm"
                      disabled={actionLoading}
                    >
                      Ship Order
                    </button>
                    <button
                      type="button"
                      className="btn btn-outline btn-sm"
                      onClick={() => setShowShipping(false)}
                    >
                      Cancel
                    </button>
                  </div>
                </form>
              </div>
            </div>
          )}
        </div>

        {/* Right Column: Status Timeline */}
        <div>
          <div className="card">
            <div className="order-info-section">
              <h3>Status History</h3>
              <div className="timeline">
                {order.statusHistory.map((h) => (
                  <div key={h.id} className="timeline-item">
                    <div className="timeline-date">
                      {new Date(h.changedAt).toLocaleString()}
                    </div>
                    <div className="timeline-content">
                      <strong>{h.fromStatus}</strong> →{" "}
                      <strong>{h.toStatus}</strong>
                      {h.notes && (
                        <div
                          style={{
                            fontSize: "0.82rem",
                            color: "var(--text-light)",
                            marginTop: "2px",
                          }}
                        >
                          {h.notes}
                        </div>
                      )}
                      <div
                        style={{
                          fontSize: "0.78rem",
                          color: "var(--text-muted)",
                        }}
                      >
                        by {h.changedBy}
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>

          {order.notes && (
            <div className="card mt-2">
              <div className="order-info-section">
                <h3>Notes</h3>
                <p style={{ color: "var(--text-light)", fontSize: "0.9rem" }}>
                  {order.notes}
                </p>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
