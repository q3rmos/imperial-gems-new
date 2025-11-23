document.addEventListener("alpine:init", () => {
    const auth = Alpine.store("auth");
    if (auth && typeof auth.init === "function") {
        auth.init();
    }

    const products = Alpine.store("products");
    if (products && typeof products.init === "function") {
        products.init();
    }

    const cart = Alpine.store("cart");
    if (cart && typeof cart.init === "function") {
        cart.init();
    }

    console.log("Imperial Gems frontend");
});