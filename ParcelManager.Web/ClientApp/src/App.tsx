import React from "react";
import { Routes, Route, Link } from "react-router-dom";
import { AppBar, Button, Toolbar } from "@mui/material";

import Home from "./pages/Home";
import AddressList from "./pages/AddressList";
import AddressForm from "./pages/AddressForm";
import ParcelList from "./pages/ParcelList";
import ParcelForm from "./pages/ParcelForm";

// =========================
// [ZADANIE 5.1] Routing + menu
// =========================
export default function App() {
  return (
    <>
      <AppBar position="static">
        <Toolbar style={{ gap: 12 }}>
          <Button color="inherit" component={Link} to="/">Home</Button>
          <Button color="inherit" component={Link} to="/addresses">Addresses</Button>
          <Button color="inherit" component={Link} to="/parcels">Parcels</Button>
        </Toolbar>
      </AppBar>

      <Routes>
        <Route path="/" element={<Home />} />

        <Route path="/addresses" element={<AddressList />} />
        <Route path="/addresses/add" element={<AddressForm />} />
        <Route path="/addresses/edit/:id" element={<AddressForm />} />

        <Route path="/parcels" element={<ParcelList />} />
        <Route path="/parcels/add" element={<ParcelForm />} />
        <Route path="/parcels/edit/:id" element={<ParcelForm />} />
      </Routes>
    </>
  );
}
