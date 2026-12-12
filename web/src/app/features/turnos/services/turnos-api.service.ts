import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { Disponibilidad, SolicitarTurnoRequest, Turno } from '../models/turno.models';

@Injectable({ providedIn: 'root' })
export class TurnosApiService {
  private readonly http = inject(HttpClient);

  consultarDisponibilidad(predio: string, fecha: string): Observable<Disponibilidad> {
    return this.http.get<Disponibilidad>(`/api/v1/predios/${encodeURIComponent(predio)}/disponibilidad`, {
      params: { fecha },
    });
  }

  solicitar(solicitud: SolicitarTurnoRequest): Observable<Turno> {
    return this.http.post<Turno>('/api/v1/turnos', solicitud);
  }
}
