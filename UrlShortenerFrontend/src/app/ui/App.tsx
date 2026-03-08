import { BrowserRouter, Route, Routes } from "react-router-dom";
import "./App.css";
import Layout from "../../features/layout/Layout";
import Login from "../../pages/login/Login";
import Home from "../../pages/home/Home";
import AuthContext from "../../features/context/authContext/AuthContext";
import { useState } from "react";
import type IUser from "../../entities/user/IUser";
import DataContext from "../../features/context/dataContext/DataContext";
import type IUrl from "../../entities/url/IUrl";

export default function App() {
    const [user, setUser] = useState<IUser | null>(null);
    const [data, setData] = useState<IUrl | null>(null);

    return (
        <AuthContext.Provider value={{ user, setUser }}>
            <DataContext.Provider value={{ data, setData }}>
                <BrowserRouter>
                    <Routes>
                        <Route path="/" element={<Layout />}>
                            <Route index element={<Home />} />
                            <Route path="login" element={<Login />} />
                        </Route>
                    </Routes>
                </BrowserRouter>
            </DataContext.Provider>
        </AuthContext.Provider>
    );
}
