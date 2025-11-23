document.addEventListener('alpine:init', () => {
    Alpine.store("cart", {
        items: [],
        total: 0,
        open: false,
        message: "",
        isError: false,

        async init() {
            const auth = Alpine.store("auth");
            if (!auth || !auth.isAuthenticated) {
                this.items = [];
                this.total = 0;
                return;
            }
            await this.refresh();
        },

        async refresh() {
            try {
                const res = await apiGet("/api/cart/");
                this.items = (res.items || res.Items || []).map(i => ({
                    productId: i.productId ?? i.ProductId,
                    name: i.name ?? i.Name,
                    sku: i.sku ?? i.Sku,
                    price: i.price ?? i.Price,
                    qty: i.qty ?? i.Qty,
                    subtotal: i.subtotal ?? i.Subtotal
                }));
                this.total = res.total ?? res.Total ?? this.items.reduce((s, x) => s + x.subtotal, 0);
            } catch {
                this.items = [];
                this.total = 0;
            }
        },
        toggleDrawer() {
            const auth = Alpine.store("auth");

            if (this.open) {
                this.open = false;
                return;
            }

            if (!auth || !auth.isAuthenticated) {
                this.message = "Please sign in to view your cart.";
                this.items = [];
                this.total = 0;
                this.open = true;
                return;
            }

            this.open = true;
            this.refresh();
        },

        clearLocal() {
            this.items = [];
            this.total = 0;
        },

        async add(productId) {
            this.message = "";
            try {
                await apiPost("/api/cart/add", { productId, qty: 1 });
                await this.refresh();
                this.open = true;
                this.message = "Product added to cart.";
                this.isError = false;
            } catch (err) {
                this.open = true
                this.isError = true;
                this.message = "Failed to add to cart.";
            }
        },

        async remove(productId) {
            this.message = "";
            try {
                await apiDelete(`/api/cart/${productId}`);
                await this.refresh();
                this.message = "Item removed.";
                this.isError = false;
            } catch (err) {
                this.message = err.message || "Failed to remove item.";
                this.isError = true;
            }
        },

        async checkout() {
            this.message = "";
            try {
                const res = await apiPost("/api/orders/checkout");
                this.message = `Order placed. ID: ${res.orderId}`;
                this.isError = false;
                await this.refresh();
            } catch (err) {
                this.message = err.message || "Checkout failed.";
                this.isError = true;
            }
        }
    });
});