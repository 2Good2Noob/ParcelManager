import React from "react";
import { Button, Stack } from "@mui/material";
import { useNavigate } from "react-router-dom";

export default function Home() {
  const nav = useNavigate();

  return (
    <div style={{ padding: 16 }}>
      <h2>Parcel Manager</h2>
      <p>Wybierz moduł:</p>

      <Stack direction="row" spacing={2}>
        <Button variant="contained" onClick={() => nav("/addresses")}>Addresses</Button>
        <Button variant="contained" onClick={() => nav("/parcels")}>Parcels</Button>
      </Stack>
    </div>
  );
}
