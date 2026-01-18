import { IParcel } from "../models/IParcel";

export const parcelService = {
  async getAll(): Promise<IParcel[]> {
    const res = await fetch("/api/Parcel");
    return await res.json();
  },

  async getById(id: string): Promise<IParcel> {
    const res = await fetch(`/api/Parcel/${id}`);
    return await res.json();
  },

  async addOrUpdate(parcel: IParcel): Promise<IParcel> {
    const res = await fetch("/api/Parcel", {
      method: parcel.id ? "PUT" : "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(parcel),
    });
    return await res.json();
  },

  async delete(id: string): Promise<void> {
    await fetch(`/api/Parcel/${id}`, { method: "DELETE" });
  },
};
