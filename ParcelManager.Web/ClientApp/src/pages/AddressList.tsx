import React, { useContext } from "react";
import { AppContext } from "../contexts/AppContext";
import { DataGrid, GridColDef } from "@mui/x-data-grid";
import { Button, Stack } from "@mui/material";
import { useNavigate } from "react-router-dom";

// =========================
// [ZADANIE 5.1] Widok - Lista adresów (grid + CRUD)
// =========================
export default function AddressList() {
  const { addresses, deleteAddress } = useContext(AppContext);
  const navigate = useNavigate();

  const cols: GridColDef[] = [
    { field: "city", headerName: "City", flex: 1 },
    { field: "zipCode", headerName: "ZipCode", flex: 1 },
    { field: "street", headerName: "Street", flex: 1 },
    { field: "buildingNumber", headerName: "Building", flex: 1 },
    { field: "apartmentNumber", headerName: "Apt", flex: 1 },
    { field: "country", headerName: "Country", flex: 1 },
    {
      field: "actions",
      headerName: "Actions",
      sortable: false,
      flex: 1,
      renderCell: (p) => (
        <Stack direction="row" spacing={1}>
          <Button size="small" variant="contained" onClick={() => navigate(`/addresses/edit/${p.row.id}`)}>
            Edit
          </Button>
          <Button
            size="small"
            variant="outlined"
            onClick={async () => {
              if (window.confirm("Usunąć adres?")) {
                await deleteAddress(p.row.id);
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
        <h2>Addresses</h2>
        <Button variant="contained" onClick={() => navigate("/addresses/add")}>
          Add
        </Button>
      </Stack>

      <div style={{ height: 520, width: "100%" }}>
        <DataGrid rows={addresses} columns={cols} getRowId={(r) => r.id!} pageSizeOptions={[5, 10]} />
      </div>
    </div>
  );
}
