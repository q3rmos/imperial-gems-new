document.addEventListener('alpine:init', () => {
    Alpine.store("auth", {
        token: null,
        role: null,
        login: null,
        expires: null,

        showLogin: false,
        showRegister: false,
        message: "",

        loginForm: { login: "", password: "" },
        registerForm: { login: "", password: "" },

        get isAuthenticated() {
            return !!this.token;
        },

        get isAdmin() {
            return this.role === "admin";
        },

        init() {
            const raw = localStorage.getItem("ig_auth");
            if (!raw) return;

            try {
                const data = JSON.parse(raw);
                this.token = data.token || null;
                this.role = data.role || null;
                this.login = data.login || null;
                this.expires = data.expires || null;
            } catch {
                
            }
        },

        save() {
            if (!this.token) {
                localStorage.removeItem("ig_auth");
                localStorage.removeItem("ig_token");
                return;
            }

            const payload = {
                token: this.token,
                role: this.role,
                login: this.login,
                expires: this.expires
            };
            localStorage.setItem("ig_auth", JSON.stringify(payload));
            localStorage.setItem("ig_token", this.token);
        },

        async loginUser() {
            this.message = "";
            try {
                const res = await apiPost("/api/auth/login", {
                    login: this.loginForm.login,
                    password: this.loginForm.password
                });

                this.token = res.token;
                this.role = res.role;
                this.login = this.loginForm.login;
                this.expires = res.expires;

                this.save();

                this.showLogin = false;
                this.loginForm.login = "";
                this.loginForm.password = "";
                this.message = "Signed in successfully.";
            } catch (err) {
                this.message = err.message || "Login failed.";
            }
        },

        async registerUser() {
            this.message = "";
            try {
                await apiPost("/api/auth/register", {
                    login: this.registerForm.login,
                    password: this.registerForm.password
                });

                this.message = "Account created. You can sign in now.";
                this.showRegister = false;
                this.showLogin = true;
            } catch (err) {
                this.message = err.message || "Registration failed.";
            }
        },

        logout() {
            this.token = null;
            this.role = null;
            this.login = null;
            this.expires = null;
            this.save();
            this.message = "Signed out.";
        }
    });
});