import { IAddress } from "../models/IAddress";

export const addressService = {
  async getAll(): Promise<IAddress[]> {
    const res = await fetch("/api/Address");
    return await res.json();
  },

  async getById(id: string): Promise<IAddress> {
    const res = await fetch(`/api/Address/${id}`);
    return await res.json();
  },

  async addOrUpdate(address: IAddress): Promise<IAddress> {
    const res = await fetch("/api/Address", {
      method: address.id ? "PUT" : "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(address),
    });
    return await res.json();
  },

  async delete(id: string): Promise<void> {
    await fetch(`/api/Address/${id}`, { method: "DELETE" });
  },
};
