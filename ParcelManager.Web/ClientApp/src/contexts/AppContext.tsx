import React, { createContext, useEffect, useState } from "react";
import { IAddress } from "../models/IAddress";
import { IParcel } from "../models/IParcel";
import { addressService } from "../services/addressService";
import { parcelService } from "../services/parcelService";

// =========================
// [ZADANIE 5.2] Context API - CRUD
// =========================
type AppContextType = {
  addresses: IAddress[];
  parcels: IParcel[];

  refreshAddresses: () => Promise<void>;
  refreshParcels: () => Promise<void>;

  saveAddress: (a: IAddress) => Promise<void>;
  deleteAddress: (id: string) => Promise<void>;

  saveParcel: (p: IParcel) => Promise<void>;
  deleteParcel: (id: string) => Promise<void>;
};

export const AppContext = createContext<AppContextType>({} as AppContextType);

export const AppProvider = ({ children }: { children: React.ReactNode }) => {
  const [addresses, setAddresses] = useState<IAddress[]>([]);
  const [parcels, setParcels] = useState<IParcel[]>([]);

  const refreshAddresses = async () => {
    const data = await addressService.getAll();
    setAddresses(data);
  };

  const refreshParcels = async () => {
    const data = await parcelService.getAll();
    setParcels(data);
  };

  const saveAddress = async (a: IAddress) => {
    await addressService.addOrUpdate(a);
    await refreshAddresses();
  };

  const deleteAddress = async (id: string) => {
    await addressService.delete(id);
    await refreshAddresses();
    await refreshParcels();
  };

  const saveParcel = async (p: IParcel) => {
    await parcelService.addOrUpdate(p);
    await refreshParcels();
  };

  const deleteParcel = async (id: string) => {
    await parcelService.delete(id);
    await refreshParcels();
  };

  useEffect(() => {
    refreshAddresses();
    refreshParcels();
  }, []);

  return (
    <AppContext.Provider
      value={{
        addresses,
        parcels,
        refreshAddresses,
        refreshParcels,
        saveAddress,
        deleteAddress,
        saveParcel,
        deleteParcel,
      }}
    >
      {children}
    </AppContext.Provider>
  );
};
