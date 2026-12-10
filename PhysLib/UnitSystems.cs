using System;
using System.Collections.Generic;

namespace PhysLib
{
    public static class UnitSystems
    {
        private static readonly Dictionary<string, double> prefixes =
			new Dictionary<string, double>
		{
			{"Q", 1e30},
			{"R", 1e27},
			{"Y", 1e24},
			{"Z", 1e21},
			{"E", 1e18},
			{"P", 1e15},
			{"T", 1e12},
			{"G", 1e9},
			{"M", 1e6},
			{"k", 1e3},
			{"h", 1e2},
			{"da", 1e1},
			{"d", 1e-1},
			{"c", 1e-2},
			{"m", 1e-3},
			{"μ", 1e-6},
			{"µ", 1e-6},
			{"u", 1e-6},
			{"n", 1e-9},
			{"p", 1e-12},
			{"f", 1e-15},
			{"a", 1e-18},
			{"z", 1e-21},
			{"y", 1e-24},
			{"r", 1e-27},
			{"q", 1e-30}
		};
        
        // Словарь единиц. Ссылаемся на статические поля Quantity, чтобы размерность
        // в точности совпадала с той, которую ожидает ToString().
        
        private static readonly Dictionary<string, (double coef, Dimension dimen, Kind ki)> unit = 
            new Dictionary<string, (double, Dimension, Kind)>
        {
            // Электричество и магнетизм
            {"A/m", (1, Quantity.Magnetization, Kind.None_kind)},
            {"H/m", (1, Quantity.MagneticConst, Kind.None_kind)},
            {"H", (1, Quantity.Inductance, Kind.None_kind)},
            {"Wb", (1, Quantity.MagneticFlux, Kind.None_kind)},
            {"T", (1, Quantity.Induction, Kind.None_kind)},
            {"q/m^2", (1, Quantity.KlnaM2, Kind.None_kind)},
            {"F/m", (1, Quantity.ElectricConst, Kind.None_kind)},
            {"F", (1, Quantity.Capacity, Kind.None_kind)},
            {"V/m", (1, Quantity.Strength, Kind.None_kind)},
            {"Ω*m", (1, Quantity.Resistivity, Kind.None_kind)},
            {"S", (1, Quantity.Conductivity, Kind.None_kind)},
            {"Ω", (1, Quantity.Resistanse, Kind.None_kind)},
            {"V", (1, Quantity.Voltage, Kind.None_kind)},
            {"q", (1, Quantity.Charge, Kind.None_kind)},
            {"A", (1, Quantity.ElectricCurrent, Kind.None_kind)},
            
            // Термодинамика
            {"J/kg", (1, Quantity.J_kg, Kind.None_kind)},
            {"J/K*mol", (1, Quantity.Molar_hc, Kind.None_kind)},
            {"J/kg*K", (1, Quantity.HC_KG, Kind.None_kind)},
            {"J/K", (1, Quantity.JK, Kind.Unknown)},
            {"K", (1, Quantity.Temperature, Kind.None_kind)},
            
            // Механика
            {"Pa", (1, Quantity.Pressure, Kind.None_kind)},
            {"W", (1, Quantity.Power, Kind.None_kind)},
            {"N/m", (1, Quantity.Stiffness, Kind.None_kind)},
            {"N*m", (1, Quantity.NM, Kind.N_m)},
            {"J", (1, Quantity.NM, Kind.Work)},
            {"N", (1, Quantity.Worse, Kind.None_kind)},
            {"m*kg/s", (1, Quantity.Impulse, Kind.None_kind)},
            {"kg/mol", (1, Quantity.Molar_mass, Kind.None_kind)},
            {"g/mol", (0.001, Quantity.Molar_mass, Kind.None_kind)},
            
            // Количество вещества и масса
            {"mol", (1, new Dimension(0,0,0,0,0,1,0), Kind.None_kind)},
            {"kg", (1, Quantity.Mass, Kind.None_kind)},
            {"tn", (1000, Quantity.Mass, Kind.None_kind)},
            {"g", (0.001, Quantity.Mass, Kind.None_kind)},
            
            // Время
            {"h", (3600, Quantity.Sec, Kind.None_kind)},
            {"min", (60, Quantity.Sec, Kind.None_kind)},
            {"s", (1, Quantity.Sec, Kind.None_kind)},
            
            // Свет и радиоактивность
            {"Hz", (1, Quantity.naS, Kind.Gz)},
            {"Bq", (1, Quantity.naS, Kind.Bq)},
            {"cd/m^2", (1, Quantity.CDnaM2, Kind.Cd_m2)},
            {"lx", (1, Quantity.CDnaM2, Kind.Lx)},
            {"lm", (1, Quantity.CD, Kind.Lm)},
            {"cd", (1, Quantity.CD, Kind.Cd)},
            {"rad/s", (1, Quantity.naS, Kind.Rad_S)},
            
            // Геометрия и углы
            //{"m^3", (1, Quantity.M3, Kind.None_kind)},
            //{"m^2", (1, Quantity.M2, Kind.None_kind)},
            {"m", (1, Quantity.M, Kind.None_kind)},
            {"rad", (1, Quantity.NONEdim, Kind.Rad)},
            {"srad", (1, Quantity.NONEdim, Kind.Srad)},
            {"°", (Math.PI / 180, Quantity.NONEdim, Kind.Rad)},
            {"′", (Math.PI / 180 / 60, Quantity.NONEdim, Kind.Rad)},
            {"″", (Math.PI / 180 / 3600, Quantity.NONEdim, Kind.Rad)}
        };

        public static UnitSystem SI { get; } =
            new UnitSystem("SI", unit, prefixes);
    }
}
