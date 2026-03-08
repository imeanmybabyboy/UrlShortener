import { useContext, useState } from "react";
import "./ui/Login.css";
import Base64 from "../shared/base64/Base64";
import AuthContext from "../../features/context/authContext/AuthContext";

export default function Login() {
    const [isPasswordHidden, setIsPasswordHidden] = useState(true);
    const { setUser } = useContext(AuthContext)!;

    const onSubmit = (e: React.SubmitEvent) => {
        e.preventDefault();
        const formData = new FormData(e.target);

        const login = formData.get("name");
        const password = formData.get("password");
        const userPass = login + ":" + password;
        const basicCredentials = Base64.encode(userPass);

        fetch("https://localhost:7247/User/ApiSignIn", {
            method: "POST",
            headers: {
                Authorization: "Basic " + basicCredentials,
            },
            credentials: "include",
        })
            .then((r) => r.json())
            .then((j) => {
                if (j.status.isOk) {
                    setUser(j.data);
                    window.location.href = "/";
                    console.log(j);
                } else alert(j.data);
            })
            .catch((e) => alert(e));
    };

    const togglePasswordVisibility = () => {
        setIsPasswordHidden((val) => !val);
    };

    return (
        <>
            <h4 className="alert alert-warning text-center">
                Log into your account
            </h4>

            <div className="d-flex justify-content-center">
                <form method="POST" onSubmit={(e) => onSubmit(e)}>
                    <div className="mb-3">
                        <label htmlFor="name" className="form-label fw-bold">
                            Login
                        </label>
                        <input
                            type="text"
                            className="form-control"
                            id="name"
                            name="name"
                            placeholder="Login"
                        />
                    </div>
                    <div className="mb-3">
                        <label
                            htmlFor="password"
                            className="form-label fw-bold"
                        >
                            Password
                        </label>
                        <div className="password-input">
                            <input
                                type={isPasswordHidden ? "password" : "text"}
                                className="form-control"
                                id="password"
                                name="password"
                                placeholder="Password"
                            />

                            <i
                                className={
                                    isPasswordHidden
                                        ? "bi bi-eye"
                                        : "bi bi-eye-slash"
                                }
                                id="password-toggler"
                                onClick={() => {
                                    togglePasswordVisibility();
                                }}
                            ></i>
                        </div>
                    </div>

                    <button className="btn btn-outline-success">Login</button>
                </form>
            </div>
        </>
    );
}
