import { useContext } from "react";
import "./ui/Home.css";
import DataContext from "../../features/context/dataContext/DataContext";
import type IUrl from "../../entities/url/IUrl";
import AuthContext from "../../features/context/authContext/AuthContext";

export default function Home() {
    const { user } = useContext(AuthContext)!;
    const { data, setData } = useContext(DataContext)!;

    const submit = (e: React.SubmitEvent) => {
        e.preventDefault();

        const form = e.target;
        const formData = new FormData(form);
        const url = formData.get("url");

        fetch("https://localhost:7247/Home/EncodeUrl", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            credentials: "include",
            body: JSON.stringify(url),
        })
            .then((r) => r.json())
            .then((j) => {
                if (!j.status.isOk) {
                    alert(j.status.phrase);
                } else {
                    alert("Successfully added");
                    setData(j.data);
                }
            })
            .catch((e) => alert(e));

        console.log(data);
    };

    const copyInitialUrl = (id: string) => {
        navigator.clipboard.writeText(id);
        alert("Copied to clipboard");
    };

    const navigateByShortUrl = (id: string) => {
        fetch("https://localhost:7247/Home/Navigate", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(id),
        })
            .then((r) => r.json())
            .then((j) => {
                window.open(j.data, "_blank");
            });
    };

    const deleteUrl = (id: string) => {
        fetch("https://localhost:7247/Home/DeleteUrl", {
            method: "DELETE",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(id),
        })
            .then((r) => r.json())
            .then((j) => console.log(j));
    };

    return (
        <>
            {user ? (
                <div>
                    <button
                        className="btn btn-outline-info mt-2"
                        type="button"
                        data-bs-toggle="collapse"
                        data-bs-target="#collapseUrl"
                        aria-controls="collapseUrl"
                    >
                        Add new URL
                    </button>

                    <div className="collapse mt-2" id="collapseUrl">
                        <div className="card card-body">
                            <form
                                onSubmit={(e) => {
                                    submit(e);
                                }}
                            >
                                <textarea
                                    className="form-control"
                                    placeholder="Paste your URL here"
                                    name="url"
                                ></textarea>

                                <button className="btn btn-outline-success mt-2">
                                    Submit
                                </button>
                            </form>
                        </div>
                    </div>
                </div>
            ) : null}

            <table className="table table-bordered mt-3">
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Initial</th>
                        <th>Shortened</th>
                        <th>User</th>
                        <th>Created</th>
                        <th>Deleted</th>
                        <th>Details</th>
                        <th>Delete?</th>
                    </tr>
                </thead>
                <tbody>
                    {data !== null &&
                        Array.isArray(data) &&
                        data.map((obj: IUrl) => (
                            <tr key={obj.id}>
                                <td id={obj.id.toString()}>{obj.id}</td>
                                <td
                                    className="text-truncate"
                                    style={{
                                        maxWidth: "150px",
                                        cursor: "pointer",
                                    }}
                                    title={"Copy " + obj.initial}
                                    onClick={() => {
                                        copyInitialUrl(obj.id.toString());
                                    }}
                                >
                                    {obj.initial}
                                </td>
                                <td
                                    className="text-truncate"
                                    style={{
                                        maxWidth: "150px",
                                        cursor: "pointer",
                                    }}
                                    title={obj.shortened}
                                    onClick={() => {
                                        navigateByShortUrl(obj.id.toString());
                                    }}
                                >
                                    {obj.shortened}
                                </td>
                                <td>{obj.userName}</td>
                                <td>
                                    {new Date(
                                        obj.createdAt,
                                    ).toLocaleDateString()}
                                </td>
                                <td>
                                    {obj.deletedAt
                                        ? new Date(
                                              obj.deletedAt,
                                          ).toLocaleDateString()
                                        : "-"}
                                </td>
                                <td>
                                    <button
                                        className="btn btn-outline-secondary"
                                        id={obj.id.toString()}
                                    >
                                        Details
                                    </button>
                                </td>
                                <td>
                                    {user?.id == obj.userId ||
                                    user?.roleName === "admin" ? (
                                        <button
                                            className="btn btn-outline-danger"
                                            id={obj.id.toString()}
                                            onClick={() => {
                                                deleteUrl(obj.id.toString());
                                            }}
                                        >
                                            X
                                        </button>
                                    ) : null}
                                </td>
                            </tr>
                        ))}
                </tbody>
            </table>
        </>
    );
}
