import { Link, Outlet, useLocation, useNavigate } from "react-router-dom";
import "./ui/Layout.css";
import { useContext, useEffect } from "react";
import AuthContext from "../context/authContext/AuthContext";
import DataContext from "../context/dataContext/DataContext";

export default function Layout() {
    const { user, setUser } = useContext(AuthContext)!;
    const { data, setData } = useContext(DataContext)!;
    const location = useLocation();
    const navigate = useNavigate();

    useEffect(() => {
        const checkAuth = async () => {
            try {
                const res = await fetch(
                    "https://localhost:7247/User/ApiSignIn",
                    {
                        method: "POST",
                        credentials: "include",
                    },
                );
                const data = await res.json();

                if (data.status.isOk) {
                    setUser(data.data);
                } else {
                    setUser(null);
                }
            } catch (err) {
                console.error("Auth check failed", err);
                setUser(null);
            }
        };
        checkAuth();
    }, [setUser]);

    useEffect(() => {
        const getData = async () => {
            try {
                const res = await fetch(
                    "https://localhost:7247/Home/ApiGetData",
                    {
                        method: "GET",
                    },
                );
                const json = await res.json();
                console.log(json);
                

                if (json.status.isOk) setData(json.data);
            } catch (err) {
                console.error("Data retrievig failed", err);
            }
        };

        getData();
    }, [setData]);

    const signOut = () => {
        fetch("https://localhost:7247/User/ApiSignOut", {
            method: "POST",
            credentials: "include",
        })
            .then((r) => r.json())
            .then((j) => alert(j.data))
            .catch((e) => console.error(e));
        setUser(null);
        navigate("/");
    };

    useEffect(() => {
        if (location.pathname.includes("login") && user) navigate("/");
    }, [location, user]);

    return (
        <>
            <header>
                <nav className="navbar bg-white border-bottom border-2 py-lg-3 px-lg-4 pe-lg-5 px-sm-3">
                    <ul className="navbar-nav d-flex flex-row gap-4 align-items-center">
                        <li className="nav-item">
                            <Link to="/" className="nav-link text-dark fw-bold">
                                Home
                            </Link>
                        </li>
                        {user !== null ? (
                            <li className="nav-link fw-bold text-dark d-flex gap-2 align-items-center">
                                <span className="">
                                    {user.name[0]}({user.roleName})
                                </span>

                                <button
                                    type="button"
                                    className="btn btn-link nav-link text-dark fw-bold p-0"
                                    onClick={signOut}
                                    id="signOut"
                                >
                                    <i className="bi bi-box-arrow-in-left"></i>{" "}
                                    Logout
                                </button>
                            </li>
                        ) : (
                            <li className="nav-item">
                                <Link
                                    to="login"
                                    className="nav-link text-dark fw-bold"
                                >
                                    <i className="bi bi-box-arrow-in-right"></i>
                                    <span className="ms-1">Login (Unauthorized)</span>
                                </Link>
                            </li>
                        )}
                    </ul>
                </nav>
            </header>

            <main className="container">
                <Outlet />
            </main>

            <footer className="footer border-top footer text-muted">
                <div className="container">&copy; 2026 - UrlShortener_v1</div>
            </footer>
        </>
    );
}
