import React, { useContext, useEffect, useState } from "react";
import { AppContext } from "../contexts/AppContext";
import { IParcel } from "../models/IParcel";
import { StatusEnum } from "../models/StatusEnum";
import { Button, MenuItem, Stack, TextField } from "@mui/material";
import { useNavigate, useParams } from "react-router-dom";
import { parcelService } from "../services/parcelService";

// =========================
// [ZADANIE 5.1] Formularz Add/Edit Parcel + wybór AddressId
// =========================
export default function ParcelForm() {
  const { saveParcel, addresses } = useContext(AppContext);
  const { id } = useParams();
  const navigate = useNavigate();

  const [model, setModel] = useState<IParcel>({
    title: "",
    senderName: "",
    receiverName: "",
    status: StatusEnum.Created,
    addressId: "",
  });

  useEffect(() => {
    if (id) {
      parcelService.getById(id).then((p) => setModel({ ...p, addressId: p.addressId }));
    }
  }, [id]);

  useEffect(() => {
    if (!id && addresses.length > 0 && !model.addressId) {
      setModel((p) => ({ ...p, addressId: addresses[0].id! }));
    }
  }, [addresses]);

  const onChange = (k: keyof IParcel, v: any) => setModel((p) => ({ ...p, [k]: v }));

  return (
    <div style={{ padding: 16, maxWidth: 700 }}>
      <h2>{id ? "Edit Parcel" : "Add Parcel"}</h2>

      <Stack spacing={2}>
        <TextField label="Title" value={model.title} onChange={(e) => onChange("title", e.target.value)} />
        <TextField label="SenderName" value={model.senderName} onChange={(e) => onChange("senderName", e.target.value)} />
        <TextField label="ReceiverName" value={model.receiverName} onChange={(e) => onChange("receiverName", e.target.value)} />

        <TextField
          select
          label="Status"
          value={model.status}
          onChange={(e) => onChange("status", Number(e.target.value))}
        >
          <MenuItem value={StatusEnum.Created}>Created</MenuItem>
          <MenuItem value={StatusEnum.InTransit}>InTransit</MenuItem>
          <MenuItem value={StatusEnum.Delivered}>Delivered</MenuItem>
        </TextField>

        <TextField
          select
          label="Address"
          value={model.addressId}
          onChange={(e) => onChange("addressId", e.target.value)}
        >
          {addresses.map((a) => (
            <MenuItem key={a.id} value={a.id}>
              {a.city}, {a.street} {a.buildingNumber}
            </MenuItem>
          ))}
        </TextField>

        <Stack direction="row" spacing={2}>
          <Button
            variant="contained"
            onClick={async () => {
              await saveParcel(model);
              navigate("/parcels");
            }}
          >
            Save
          </Button>
          <Button variant="outlined" onClick={() => navigate("/parcels")}>Cancel</Button>
        </Stack>
      </Stack>
    </div>
  );
}
