import type IUrl from "../../../../entities/url/IUrl";

export default interface IDataContext {
    data: IUrl | null;
    setData: (data: IUrl | null) => void;
}
