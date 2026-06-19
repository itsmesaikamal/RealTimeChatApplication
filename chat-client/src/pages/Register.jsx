import { useState } from "react";
import { Link } from "react-router-dom";
import api from "../api/api";
import "../styles/auth.css";

export default function Register() {

    const [name, setName] =
        useState("");

    const [email, setEmail] =
        useState("");

    const [password, setPassword] =
        useState("");

    const [error, setError] =
        useState("");

    const [loading, setLoading] =
        useState(false);

    const register = async () => {

        try {

            setLoading(true);
            setError("");

            await api.post(
                "/auth/register",
                {
                    name,
                    email,
                    password
                });

            window.location.href =
                "/";

        }
        catch (error) {

            setError(
                error.response?.data?.message
                || "Registration failed");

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
                    Create Account
                </h1>

                <p className="auth-subtitle">
                    Start chatting in seconds
                </p>

                {
                    error &&
                    <div className="error-message">
                        {error}
                    </div>
                }

                <input
                    className="auth-input"
                    placeholder="Full Name"
                    value={name}
                    onChange={(e) =>
                        setName(
                            e.target.value)}
                />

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
                    onClick={register}
                    disabled={loading}
                >
                    {
                        loading
                            ? "Creating Account..."
                            : "Register"
                    }
                </button>

                <div className="auth-link">
                    Already have an account?
                    {" "}
                    <Link to="/">
                        Login
                    </Link>
                </div>

            </div>

        </div>
    );
}