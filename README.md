# Ingreso Evento

App MAUI Android para registrar el ingreso a eventos. La URL de la API se configura en el dispositivo.

## Releases

- PR a `dev` (etiqueta `bugfix` por defecto, `feature` o `breaking`): compila el APK firmado con la versión `X.Y.Z-rc.N`. Al mergear se publica ese mismo APK como pre-release.
- PR `dev` -> `main`: publica la estable `X.Y.Z`.
- La versión sale de los tags; no se edita en el `.csproj`.
- Solo se permite merge commit.
