document.addEventListener('alpine:init', () => {
    Alpine.store("admin", {
        open: false,
        message: "",
        form: {
            sku: "",
            name: "",
            category: "",
            metal: "",
            color: "",
            gemstone: "",
            gemCut: "",
            gemCarat: "",
            size: "",
            weightGr: "",
            price: "",
            stock: "",
            mainImageUrl: ""
        },

        toggle() {
            this.open = !this.open;
            this.message = "";
        },

        resetForm() {
            this.form = {
                sku: "",
                name: "",
                category: "",
                metal: "",
                color: "",
                gemstone: "",
                gemCut: "",
                gemCarat: "",
                size: "",
                weightGr: "",
                price: "",
                stock: "",
                mainImageUrl: ""
            };
        },

        async createProduct() {
            this.message = "";

            const f = this.form;

            const requiredText = [
                ["sku", "SKU"],
                ["name", "Name"],
                ["category", "Category"],
                ["metal", "Metal"],
                ["color", "Color"],
                ["gemstone", "Gemstone"],
                ["gemCut", "Gem cut"],
                ["size", "Size"],
            ];

            for (const [key, label] of requiredText) {
                if (!f[key] || String(f[key]).trim() === "") {
                    this.message = `${label} is required.`;
                    return;
                }
            }

            const requiredNumbers = [
                ["gemCarat", "Gem carat"],
                ["weightGr", "Weight (g)"],
                ["price", "Price"],
                ["stock", "Stock"]
            ];
            
            for (const [key, label] of requiredNumbers) {
                const value = Number(f[key]);
                if (!Number.isFinite(value) || value <= 0) {
                    this.message = `${label} must be a positive number.`;
                    return;
                }
            }

            try {
                await apiPost("/api/products/", {
                    sku: this.form.sku,
                    name: this.form.name,
                    category: this.form.category,
                    metal: this.form.metal,
                    color: this.form.color,
                    gemstone: this.form.gemstone,
                    gemCut: this.form.gemCut,
                    gemCarat: Number(this.form.gemCarat),
                    size: this.form.size,
                    weightGr: Number(this.form.weightGr),
                    price: Number(this.form.price),
                    stock: Number(this.form.stock),
                    mainImageUrl: this.form.mainImageUrl
                });

                this.message = "Product created.";
                this.resetForm();
                Alpine.store("products").load();
            } catch (err) {
                this.message = err.message || "Failed to create product.";
            }
        }
    });
});