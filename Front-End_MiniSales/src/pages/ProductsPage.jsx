import React, { useState, useEffect } from "react";
import { getProducts, getCategories } from "../api";

export default function ProductsPage() {
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [selectedCategory, setSelectedCategory] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([getProducts(), getCategories()])
      .then(([p, c]) => {
        setProducts(p);
        setCategories(c);
      })
      .catch(console.error)
      .finally(() => setLoading(false));
  }, []);

  const filteredProducts = selectedCategory
    ? products.filter((p) => p.categoryId === selectedCategory)
    : products;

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
        <h1>Products</h1>
        <p>
          {products.length} technology products across {categories.length}{" "}
          categories
        </p>
      </div>

      <div className="category-filter">
        <button
          className={`category-chip ${selectedCategory === null ? "active" : ""}`}
          onClick={() => setSelectedCategory(null)}
        >
          All ({products.length})
        </button>
        {categories.map((c) => (
          <button
            key={c.id}
            className={`category-chip ${selectedCategory === c.id ? "active" : ""}`}
            onClick={() => setSelectedCategory(c.id)}
          >
            {c.name} ({c.productCount})
          </button>
        ))}
      </div>

      <div className="product-grid">
        {filteredProducts.map((product) => (
          <div key={product.id} className="product-card">
            <div className="product-category">{product.categoryName}</div>
            <div className="product-name">{product.name}</div>
            <div className="product-desc">{product.description}</div>
            <div className="product-footer">
              <span className="product-price">${product.price.toFixed(2)}</span>
              <span className="product-stock">
                Stock: {product.stockQuantity}
              </span>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
