const API_BASE = "/api";

async function request(url, options = {}) {
  const response = await fetch(`${API_BASE}${url}`, {
    headers: { "Content-Type": "application/json", ...options.headers },
    ...options,
  });

  if (!response.ok) {
    const error = await response
      .json()
      .catch(() => ({ message: "Request failed" }));
    throw new Error(error.message || `HTTP ${response.status}`);
  }

  return response.json();
}

// Setup
export const getSetupStatus = () => request("/setup/status");
export const connectDatabase = (credentials) =>
  request("/setup/connect", {
    method: "POST",
    body: JSON.stringify(credentials),
  });

// Dashboard
export const getDashboard = () => request("/dashboard");

// Categories
export const getCategories = () => request("/categories");

// Products
export const getProducts = (categoryId) =>
  request(`/products${categoryId ? `?categoryId=${categoryId}` : ""}`);

// Customers
export const getCustomers = () => request("/customers");
export const createCustomer = (data) =>
  request("/customers", { method: "POST", body: JSON.stringify(data) });

// Orders
export const getOrders = (status) =>
  request(`/orders${status ? `?status=${status}` : ""}`);
export const getOrder = (id) => request(`/orders/${id}`);
export const createOrder = (data) =>
  request("/orders", { method: "POST", body: JSON.stringify(data) });
export const updateOrderStatus = (id, data) =>
  request(`/orders/${id}/status`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
export const addShipping = (id, data) =>
  request(`/orders/${id}/shipping`, {
    method: "POST",
    body: JSON.stringify(data),
  });
export const createInvoice = (id, data) =>
  request(`/orders/${id}/invoice`, {
    method: "POST",
    body: JSON.stringify(data),
  });
export const markInvoicePaid = (id) =>
  request(`/orders/${id}/invoice/pay`, {
    method: "PUT",
  });
