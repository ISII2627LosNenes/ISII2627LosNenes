UPDATE dbo.Libro
SET stock = 0
WHERE titulo IN (
    'Fahrenheit 451',
    'Roma Soy Yo',
    'El Nombre del Viento',
    'El Médico',
    'Dune',
    'Patrones de Diseño'
);