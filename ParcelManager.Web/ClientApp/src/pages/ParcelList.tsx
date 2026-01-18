import React, { useContext } from "react";
import { AppContext } from "../contexts/AppContext";
import { DataGrid, GridColDef } from "@mui/x-data-grid";
import { Button, Stack } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { StatusEnum } from "../models/StatusEnum";

// =========================
// [ZADANIE 5.1] Widok - Lista przesyłek (grid + CRUD + adres)
// =========================
export default function ParcelList() {
  const { parcels, deleteParcel } = useContext(AppContext);
  const navigate = useNavigate();

  const cols: GridColDef[] = [
    { field: "title", headerName: "Title", flex: 1 },
    { field: "senderName", headerName: "Sender", flex: 1 },
    { field: "receiverName", headerName: "Receiver", flex: 1 },
    {
      field: "status",
      headerName: "Status",
      flex: 1,
      valueGetter: (p) => StatusEnum[p.row.status as any] ?? p.row.status,
    },
    {
      field: "createdAt",
      headerName: "CreatedAt",
      flex: 1,
      valueGetter: (p) => (p.row.createdAt ? new Date(p.row.createdAt).toLocaleString() : ""),
    },
    {
      field: "address",
      headerName: "Address",
      flex: 2,
      valueGetter: (p) => {
        const a = p.row.address;
        return a ? `${a.city}, ${a.street} ${a.buildingNumber}` : "";
      },
    },
    {
      field: "actions",
      headerName: "Actions",
      sortable: false,
      flex: 1,
      renderCell: (p) => (
        <Stack direction="row" spacing={1}>
          <Button size="small" variant="contained" onClick={() => navigate(`/parcels/edit/${p.row.id}`)}>
            Edit
          </Button>
          <Button
            size="small"
            variant="outlined"
            onClick={async () => {
              if (window.confirm("Usunąć przesyłkę?")) {
                await deleteParcel(p.row.id);
              }
            }}
          >
            Delete
          </Button>
        </Stack>
      ),
    },
  ];

  return (
    <div style={{ padding: 16 }}>
      <Stack direction="row" justifyContent="space-between" alignItems="center" sx={{ mb: 2 }}>
        <h2>Parcels</h2>
        <Button variant="contained" onClick={() => navigate("/parcels/add")}>Add</Button>
      </Stack>

      <div style={{ height: 520, width: "100%" }}>
        <DataGrid rows={parcels} columns={cols} getRowId={(r) => r.id!} pageSizeOptions={[5, 10]} />
      </div>
    </div>
  );
}
