import { useState } from "react";
import { Link } from "react-router-dom";
import api from "../api/api";
import "../styles/auth.css";

export default function Login() {

    const [email, setEmail] =
        useState("");

    const [password, setPassword] =
        useState("");

    const [error, setError] =
        useState("");

    const [loading, setLoading] =
        useState(false);

    const login = async () => {

        try {

            setLoading(true);
            setError("");

            const response =
                await api.post(
                    "/auth/login",
                    {
                        email,
                        password
                    });

            localStorage.setItem(
                "token",
                response.data.token);
            localStorage.setItem(
                "token",
                response.data.token);

            localStorage.setItem(
                "userId",
                response.data.userId);

            localStorage.setItem(
                "userName",
                response.data.name);
            window.location.href =
                "/chat";

        }
        catch (error) {

            setError(
                error.response?.data?.message
                || "Invalid credentials");

            console.log(error);
        }
        finally {
            setLoading(false);
        }
    };

    return (

        <div className="auth-container">

            <div className="auth-card">

                <h1 className="auth-title">
                    Welcome Back
                </h1>

                <p className="auth-subtitle">
                    Sign in to continue chatting
                </p>

                {
                    error &&
                    <div className="error-message">
                        {error}
                    </div>
                }

                <input
                    className="auth-input"
                    placeholder="Email Address"
                    value={email}
                    onChange={(e) =>
                        setEmail(
                            e.target.value)}
                />

                <input
                    className="auth-input"
                    type="password"
                    placeholder="Password"
                    value={password}
                    onChange={(e) =>
                        setPassword(
                            e.target.value)}
                />

                <button
                    className="auth-btn"
                    onClick={login}
                    disabled={loading}
                >
                    {
                        loading
                            ? "Signing In..."
                            : "Sign In"
                    }
                </button>

                <div className="auth-link">
                    Don't have an account?
                    {" "}
                    <Link to="/register">
                        Register
                    </Link>
                </div>

            </div>

        </div>
    );
}