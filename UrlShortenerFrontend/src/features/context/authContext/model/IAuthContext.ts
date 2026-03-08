import type IUser from "../../../../entities/user/IUser";

export default interface IAuthContext {
    user: IUser | null;
    setUser: (user: IUser | null) => void;
}
