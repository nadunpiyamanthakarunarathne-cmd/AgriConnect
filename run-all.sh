#!/usr/bin/env bash
# Starts every project that exists in src/. Ctrl+C stops all.
trap 'kill 0' EXIT
for p in AdminService FarmerService SupplierService OfficerService Gateway Admin.Web Farmer.Web Supplier.Web Officer.Web; do
  [ -d "src/$p" ] && dotnet run --project "src/$p" &
done
wait
