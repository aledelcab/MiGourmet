const state = {
  cartId: null,
  cart: null,
  products: []
};

const productGrid = document.getElementById("productGrid");
const cartPanel = document.getElementById("cartPanel");
const backdrop = document.getElementById("backdrop");
const cartButton = document.getElementById("cartButton");
const closeCart = document.getElementById("closeCart");
const cartItems = document.getElementById("cartItems");
const cartTotal = document.getElementById("cartTotal");
const cartCount = document.getElementById("cartCount");
const checkoutForm = document.getElementById("checkoutForm");
const checkoutMessage = document.getElementById("checkoutMessage");

init();

async function init() {
  state.cartId = getOrCreateCartId();
  await Promise.all([loadProducts(), loadCart()]);
  bindEvents();
}

function bindEvents() {
  cartButton.addEventListener("click", openCart);
  closeCart.addEventListener("click", closeCartPanel);
  backdrop.addEventListener("click", closeCartPanel);
  checkoutForm.addEventListener("submit", checkout);
}

function getOrCreateCartId() {
  const key = "webgourmet_cart_id";
  let id = localStorage.getItem(key);

  if (!id) {
    id = crypto.randomUUID();
    localStorage.setItem(key, id);
  }

  return id;
}

async function api(url, options = {}) {
  const response = await fetch(url, {
    headers: { "Content-Type": "application/json" },
    ...options
  });

  const data = await response.json();
  if (!response.ok) {
    throw new Error(data.message ?? "Error en la peticion.");
  }

  return data;
}

async function loadProducts() {
  const products = await api("/api/catalog/products");
  state.products = products;
  renderProducts();
}

async function loadCart() {
  state.cart = await api(`/api/cart/${state.cartId}`);
  renderCart();
}

function renderProducts() {
  productGrid.innerHTML = state.products.map(product => `
    <article class="product-card">
      <img src="${product.imageUrl}" alt="${product.name}" />
      <div class="product-info">
        <p class="eyebrow">${product.category}</p>
        <h3>${product.name}</h3>
        <p>${product.description}</p>
        <div class="product-meta">
          <span class="price">${money(product.price, product.currency)}</span>
          <button class="btn btn-primary" data-product-id="${product.id}">Anadir</button>
        </div>
      </div>
    </article>
  `).join("");

  [...document.querySelectorAll("[data-product-id]")].forEach(button => {
    button.addEventListener("click", () => addToCart(button.dataset.productId));
  });
}

function renderCart() {
  const items = state.cart?.items ?? [];
  cartCount.textContent = items.reduce((sum, item) => sum + item.quantity, 0);

  if (!items.length) {
    cartItems.innerHTML = "<p class=\"eyebrow\">Tu cesta esta vacia.</p>";
    cartTotal.textContent = money(0, "EUR");
    return;
  }

  cartItems.innerHTML = items.map(item => `
    <div class="cart-row">
      <div>${item.name}</div>
      <small>${money(item.unitPrice, item.currency)} x ${item.quantity}</small>
      <div><strong>${money(item.total, item.currency)}</strong></div>
      <div class="cart-row-actions">
        <button data-action="minus" data-product-id="${item.productId}" data-qty="${item.quantity}">-</button>
        <button data-action="plus" data-product-id="${item.productId}" data-qty="${item.quantity}">+</button>
        <button data-action="remove" data-product-id="${item.productId}">Eliminar</button>
      </div>
    </div>
  `).join("");

  cartTotal.textContent = money(state.cart.total, state.cart.currency);

  [...document.querySelectorAll("[data-action]")].forEach(button => {
    button.addEventListener("click", () => handleCartAction(button));
  });
}

async function addToCart(productId) {
  const payload = { productId, quantity: 1 };
  const result = await api(`/api/cart/${state.cartId}/items`, {
    method: "POST",
    body: JSON.stringify(payload)
  });

  state.cart = result;
  renderCart();
  openCart();
}

async function handleCartAction(button) {
  const action = button.dataset.action;
  const productId = button.dataset.productId;

  if (action === "remove") {
    state.cart = await api(`/api/cart/${state.cartId}/items/${productId}`, { method: "DELETE" });
    renderCart();
    return;
  }

  const qty = Number(button.dataset.qty);
  const next = action === "plus" ? qty + 1 : qty - 1;

  if (next <= 0) {
    state.cart = await api(`/api/cart/${state.cartId}/items/${productId}`, { method: "DELETE" });
    renderCart();
    return;
  }

  const payload = { quantity: next };
  const result = await api(`/api/cart/${state.cartId}/items/${productId}`, {
    method: "PUT",
    body: JSON.stringify(payload)
  });

  state.cart = result;
  renderCart();
}

async function checkout(event) {
  event.preventDefault();

  const formData = new FormData(checkoutForm);
  const payload = {
    cartId: state.cartId,
    customerName: formData.get("customerName"),
    customerEmail: formData.get("customerEmail"),
    shippingAddress: formData.get("shippingAddress"),
    paymentProvider: formData.get("paymentProvider")
  };

  try {
    const result = await api("/api/checkout", {
      method: "POST",
      body: JSON.stringify(payload)
    });

    checkoutMessage.textContent = `Pago confirmado (${result.paymentReference})`;
    localStorage.removeItem("webgourmet_cart_id");
    state.cartId = getOrCreateCartId();
    await loadCart();
    checkoutForm.reset();
  } catch (error) {
    checkoutMessage.textContent = error.message;
  }
}

function openCart() {
  cartPanel.classList.add("open");
  backdrop.classList.add("show");
  cartPanel.setAttribute("aria-hidden", "false");
}

function closeCartPanel() {
  cartPanel.classList.remove("open");
  backdrop.classList.remove("show");
  cartPanel.setAttribute("aria-hidden", "true");
}

function money(value, currency) {
  return new Intl.NumberFormat("es-ES", {
    style: "currency",
    currency
  }).format(value);
}
