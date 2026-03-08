import { createContext } from "react";
import type IDataContext from "./model/IDataContext";

const DataContext = createContext<IDataContext | undefined>(undefined);
export default DataContext;
