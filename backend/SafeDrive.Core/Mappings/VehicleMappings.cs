using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Mappings
{
    public static class VehicleMappings
    {
        public static VehicleResponseDto ToDto(this Vehicle vehicle)
        {
            return new VehicleResponseDto(
                vehicle.Id,
                vehicle.PlateNumber,
                vehicle.Model,
                vehicle.Type,
                vehicle.Year,
                vehicle.PhotoUrl);
        }

        public static VehicleTripResponseDto ToVehicleTripDto(this Trip trip)
        {
            return new VehicleTripResponseDto(
                trip.Id,
                trip.StartedAt,
                trip.EndedAt,
                trip.DistanceKm);
        }

        public static Vehicle ToEntity(this CreateVehicleDto dto)
        {
            return new Vehicle
            {
                PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant(),
                Model = dto.Model.Trim(),
                Type = dto.Type,
                Year = dto.Year,
                PhotoUrl = string.IsNullOrWhiteSpace(dto.PhotoUrl) ? null : dto.PhotoUrl.Trim()
            };
        }

        public static void ApplyUpdate(this Vehicle vehicle, UpdateVehicleDto dto)
        {
            vehicle.PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant();
            vehicle.Model = dto.Model.Trim();
            vehicle.Type = dto.Type;
            vehicle.Year = dto.Year;

            // Preserve the existing photo URL when no new photo is uploaded
            if (!string.IsNullOrWhiteSpace(dto.PhotoUrl))
                vehicle.PhotoUrl = dto.PhotoUrl.Trim();
        }
    }
}