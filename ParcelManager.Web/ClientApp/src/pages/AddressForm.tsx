import React, { useContext, useEffect, useState } from "react";
import { AppContext } from "../contexts/AppContext";
import { IAddress } from "../models/IAddress";
import { Button, Stack, TextField } from "@mui/material";
import { useNavigate, useParams } from "react-router-dom";
import { addressService } from "../services/addressService";

// =========================
// [ZADANIE 5.1] Formularz Add/Edit Address
// =========================
export default function AddressForm() {
  const { saveAddress } = useContext(AppContext);
  const { id } = useParams();
  const navigate = useNavigate();

  const [model, setModel] = useState<IAddress>({
    city: "",
    zipCode: "",
    street: "",
    buildingNumber: "",
    apartmentNumber: "",
    country: "",
  });

  useEffect(() => {
    if (id) {
      addressService.getById(id).then(setModel);
    }
  }, [id]);

  const onChange = (k: keyof IAddress, v: any) => setModel((p) => ({ ...p, [k]: v }));

  return (
    <div style={{ padding: 16, maxWidth: 700 }}>
      <h2>{id ? "Edit Address" : "Add Address"}</h2>

      <Stack spacing={2}>
        <TextField label="City" value={model.city} onChange={(e) => onChange("city", e.target.value)} />
        <TextField label="ZipCode" value={model.zipCode} onChange={(e) => onChange("zipCode", e.target.value)} />
        <TextField label="Street" value={model.street} onChange={(e) => onChange("street", e.target.value)} />
        <TextField label="BuildingNumber" value={model.buildingNumber} onChange={(e) => onChange("buildingNumber", e.target.value)} />
        <TextField label="ApartmentNumber (optional)" value={model.apartmentNumber} onChange={(e) => onChange("apartmentNumber", e.target.value)} />
        <TextField label="Country" value={model.country} onChange={(e) => onChange("country", e.target.value)} />

        <Stack direction="row" spacing={2}>
          <Button
            variant="contained"
            onClick={async () => {
              await saveAddress(model);
              navigate("/addresses");
            }}
          >
            Save
          </Button>
          <Button variant="outlined" onClick={() => navigate("/addresses")}>Cancel</Button>
        </Stack>
      </Stack>
    </div>
  );
}
