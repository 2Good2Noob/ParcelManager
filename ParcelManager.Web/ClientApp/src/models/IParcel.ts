import { StatusEnum } from "./StatusEnum";
import { IAddress } from "./IAddress";

export interface IParcel {
  id?: string;
  title: string;
  senderName: string;
  receiverName: string;
  status: StatusEnum;
  createdAt?: string;

  addressId: string;
  address?: IAddress;
}
