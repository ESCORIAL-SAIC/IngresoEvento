# Ingreso Evento

App MAUI Android para registrar el ingreso a eventos. La URL de la API se configura en el dispositivo.

Hay una versión web equivalente (`IngresoEvento.Web`, Blazor WebAssembly) que se publica en `/ingreso` del mismo host de la API. El APK y la web conviven: comparten `IngresoEvento.Core` (DTOs y cliente de la API) y se versionan por separado.

## Releases

- PR a `dev` (etiqueta `bugfix` por defecto, `feature` o `breaking`): compila el APK firmado con la versión `X.Y.Z-rc.N`. Al mergear se publica ese mismo APK como pre-release.
- PR `dev` -> `main`: publica la estable `X.Y.Z`.
- La versión sale de los tags; no se edita en el `.csproj`.
- Solo se permite merge commit.

## Web (`IngresoEvento.Web`)

- Pipeline propio (`build-web-pr.yml` y `publicar-web.yml`), igual que el del APK pero con tags `web-X.Y.Z` / `web-X.Y.Z-rc.N`. El artefacto es `ingreso-web-<versión>.zip`.
- Un cambio solo en el APK no genera release de la web, y viceversa. Un cambio en `IngresoEvento.Core` los genera a los dos.
- Los check obligatorios de los rulesets son `Compilar web` (se agrega junto a `Compilar APK`) y `test`.
- Al publicar una estable (`dev` -> `main`) con cambios en la web, el job `desplegar` corre en un runner self-hosted del servidor (etiqueta `iis-ingreso`, solo para este job) y ejecuta un script local que instala el zip sin cortar el sitio y hace rollback automático si falla. Los rc no despliegan.
- El runner corre con privilegios altos: no usarlo en workflows de PR.
