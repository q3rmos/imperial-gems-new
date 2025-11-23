document.addEventListener('alpine:init', () => {
    Alpine.store("products", {
        items: [],
        total: 0,
        page: 1,
        pageSize: 12,
        loading: false,

        filters: {
            q: "",
            category: "",
            metal: "",
            min: null,
            max: null,
            sort: ""
        },

        async init() {
            await this.load();
        },

        async load() {
            this.loading = true;

            const params = new URLSearchParams();
            if (this.filters.category) params.append("cat", this.filters.category);
            if (this.filters.metal) params.append("metal", this.filters.metal);
            if (this.filters.q) params.append("q", this.filters.q);
            if (this.filters.min != null && this.filters.min !== "") params.append("min", this.filters.min);
            if (this.filters.max != null && this.filters.max !== "") params.append("max", this.filters.max);
            if (this.filters.sort) params.append("sort", this.filters.sort);

            params.append("page", this.page);
            params.append("pageSize", this.pageSize);

            try {
                const res = await apiGet(`/api/products/?${params.toString()}`);
                this.items = res.items || res.Items || [];
                this.total = res.total || res.Total || 0;
                this.page = res.page || res.Page || this.page;
                this.pageSize = res.pageSize || res.PageSize || this.pageSize;
            } catch (err) {
                console.error(err);
            } finally {
                this.loading = false;
            }
        },

        resetFilters() {
            this.filters = {
                q: "",
                category: "",
                metal: "",
                min: null,
                max: null,
                sort: ""
            };
            this.page = 1;
            this.load();
        },

        nextPage() {
            if (!this.hasMore()) return;
            this.page += 1;
            this.load();
        },

        prevPage() {
            if (this.page <= 1) return;
            this.page -= 1;
            this.load();
        },

        hasMore() {
            return this.page * this.pageSize < this.total;
        }
    });
});