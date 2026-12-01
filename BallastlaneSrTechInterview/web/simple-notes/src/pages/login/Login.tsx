import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import { authService, type LoginCredentials } from "../../services/authService";
import "./Login.css";

export const Login: React.FC = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!email || !password) {
      setError("Please enter both email and password.");
      return;
    }
    try {
      const data = await authService.login({
        username: email,
        password,
      } as LoginCredentials);
      if (data) {
        localStorage.setItem("user", JSON.stringify(data));
        navigate("/dashboard");
      }
    } catch (error) {
      setError(`${error}`);
    }
  };

  return (
    <div className="login-page">
      <div className="login-container">
        <h2>Sign In</h2>
        <h3>Welcome to Simple Notes</h3>

        {error && <p>{error}</p>}

        <form onSubmit={handleSubmit}>
          <div>
            <label htmlFor="email">Username</label>
            <input
              id="email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>

          <div>
            <label htmlFor="password">Password</label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>

          <button onClick={handleSubmit} type="submit">
            Sign In
          </button>
        </form>
      </div>
    </div>
  );
};
