import React, { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { getCustomers, getProducts, getCategories, createOrder } from "../api";

export default function CreateOrderPage() {
  const navigate = useNavigate();
  const [customers, setCustomers] = useState([]);
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [selectedCustomer, setSelectedCustomer] = useState("");
  const [selectedCategory, setSelectedCategory] = useState("");
  const [notes, setNotes] = useState("");
  const [cart, setCart] = useState([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    Promise.all([getCustomers(), getProducts(), getCategories()])
      .then(([c, p, cat]) => {
        setCustomers(c);
        setProducts(p);
        setCategories(cat);
      })
      .catch(console.error)
      .finally(() => setLoading(false));
  }, []);

  const filteredProducts = selectedCategory
    ? products.filter((p) => p.categoryId === parseInt(selectedCategory))
    : products;

  const addToCart = (product) => {
    setCart((prev) => {
      const existing = prev.find((item) => item.productId === product.id);
      if (existing) {
        return prev.map((item) =>
          item.productId === product.id
            ? { ...item, quantity: item.quantity + 1 }
            : item,
        );
      }
      return [
        ...prev,
        {
          productId: product.id,
          productName: product.name,
          unitPrice: product.price,
          quantity: 1,
          maxStock: product.stockQuantity,
        },
      ];
    });
  };

  const updateQuantity = (productId, delta) => {
    setCart((prev) =>
      prev
        .map((item) => {
          if (item.productId === productId) {
            const newQty = item.quantity + delta;
            if (newQty <= 0) return null;
            if (newQty > item.maxStock) return item;
            return { ...item, quantity: newQty };
          }
          return item;
        })
        .filter(Boolean),
    );
  };

  const removeFromCart = (productId) => {
    setCart((prev) => prev.filter((item) => item.productId !== productId));
  };

  const subTotal = cart.reduce(
    (sum, item) => sum + item.unitPrice * item.quantity,
    0,
  );
  const tax = Math.round(subTotal * 0.08 * 100) / 100;
  const total = subTotal + tax;

  const handleSubmit = async () => {
    if (!selectedCustomer) {
      setError("Please select a customer");
      return;
    }
    if (cart.length === 0) {
      setError("Please add at least one product");
      return;
    }

    setError("");
    setSubmitting(true);
    try {
      const order = await createOrder({
        customerId: parseInt(selectedCustomer),
        notes,
        items: cart.map((item) => ({
          productId: item.productId,
          quantity: item.quantity,
        })),
      });
      navigate(`/orders/${order.id}`);
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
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

  return (
    <div>
      <div className="page-header">
        <h1>Create New Order</h1>
        <p>Select a customer and add products to the order</p>
      </div>

      {error && <div className="alert alert-error">{error}</div>}

      <div className="order-form-layout">
        {/* Left: Product Selection */}
        <div>
          <div className="card mb-3">
            <h3 style={{ marginBottom: "16px" }}>Select Customer</h3>
            <div className="form-group">
              <select
                value={selectedCustomer}
                onChange={(e) => setSelectedCustomer(e.target.value)}
              >
                <option value="">-- Choose a customer --</option>
                {customers.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.firstName} {c.lastName} — {c.email}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="card">
            <h3 style={{ marginBottom: "16px" }}>Add Products</h3>
            <div className="form-group">
              <select
                value={selectedCategory}
                onChange={(e) => setSelectedCategory(e.target.value)}
              >
                <option value="">All Categories</option>
                {categories.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.name} ({c.productCount})
                  </option>
                ))}
              </select>
            </div>

            <div style={{ maxHeight: "400px", overflowY: "auto" }}>
              {filteredProducts.map((product) => (
                <div
                  key={product.id}
                  className="cart-item"
                  style={{ cursor: "pointer" }}
                  onClick={() => addToCart(product)}
                >
                  <div>
                    <div className="cart-item-name">{product.name}</div>
                    <div className="cart-item-details">
                      {product.categoryName} · Stock: {product.stockQuantity}
                    </div>
                  </div>
                  <div className="cart-item-total">
                    ${product.price.toFixed(2)}
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Right: Cart & Summary */}
        <div>
          <div className="card mb-3">
            <h3 style={{ marginBottom: "16px" }}>
              Order Cart ({cart.length} items)
            </h3>

            {cart.length === 0 ? (
              <div className="empty-state" style={{ padding: "30px" }}>
                <div className="empty-icon">🛒</div>
                <p>Click on products to add them</p>
              </div>
            ) : (
              <div className="cart-items">
                {cart.map((item) => (
                  <div key={item.productId} className="cart-item">
                    <div style={{ flex: 1 }}>
                      <div className="cart-item-name">{item.productName}</div>
                      <div className="cart-item-details">
                        ${item.unitPrice.toFixed(2)} each
                      </div>
                    </div>
                    <div className="qty-controls">
                      <button
                        onClick={() => updateQuantity(item.productId, -1)}
                      >
                        −
                      </button>
                      <span>{item.quantity}</span>
                      <button onClick={() => updateQuantity(item.productId, 1)}>
                        +
                      </button>
                    </div>
                    <div
                      className="cart-item-total"
                      style={{ minWidth: "80px", textAlign: "right" }}
                    >
                      ${(item.unitPrice * item.quantity).toFixed(2)}
                    </div>
                    <button
                      onClick={() => removeFromCart(item.productId)}
                      title="Remove"
                    >
                      ✕
                    </button>
                  </div>
                ))}
              </div>
            )}

            <div className="order-summary">
              <div className="summary-row">
                <span>Subtotal</span>
                <span>${subTotal.toFixed(2)}</span>
              </div>
              <div className="summary-row">
                <span>Tax (8%)</span>
                <span>${tax.toFixed(2)}</span>
              </div>
              <div className="summary-row total">
                <span>Total</span>
                <span>${total.toFixed(2)}</span>
              </div>
            </div>
          </div>

          <div className="card mb-3">
            <div className="form-group">
              <label>Order Notes (optional)</label>
              <textarea
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                placeholder="Any special instructions..."
              />
            </div>
          </div>

          <button
            className="btn btn-primary btn-block"
            onClick={handleSubmit}
            disabled={submitting || cart.length === 0 || !selectedCustomer}
          >
            {submitting
              ? "Creating Order..."
              : `Place Order — $${total.toFixed(2)}`}
          </button>
        </div>
      </div>
    </div>
  );
}
