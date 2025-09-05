import { Component, OnInit } from '@angular/core';
import * as Chartist from 'chartist';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

interface Utilisateur {
  id: string;
  nomPrenom: string;
  isActif: boolean;
}

interface FicheReclamation {
  id: string;
}

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {

  totalUsers = 0;
  totalActiveUsers = 0;
  totalInactiveUsers = 0;
  totalReclamations = 0;

  users: Utilisateur[] = [];
  reclamations: FicheReclamation[] = [];

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats() {
    // ✅ Fetch all users
    this.http.get<Utilisateur[]>(`${environment.apiBaseUrl}/utilisateur/all`).subscribe(users => {
      this.users = users;
      this.totalUsers = users.length;
      this.totalActiveUsers = users.filter(u => u.isActif).length;
      this.totalInactiveUsers = this.totalUsers - this.totalActiveUsers;

      this.initPieChart();
      this.initBarChart();
    });

    // ✅ Fetch reclamations
    this.http.get<FicheReclamation[]>(`${environment.apiBaseUrl}/ficheReclamations`).subscribe(recs => {
      this.reclamations = recs;
      this.totalReclamations = recs.length;

      // refresh bar chart when recs arrive
      this.initBarChart();
    });
  }

  initPieChart() {
    const data = {
      labels: ['Active', 'Inactive'],
      series: [this.totalActiveUsers, this.totalInactiveUsers]
    };

    const options: any = {
      donut: false, // 🔥 full pie (no hole)
      showLabel: true,
      chartPadding: 20,
      labelInterpolationFnc: (value: string, index: number) => {
        const count = data.series[index];
        const percent = this.totalUsers > 0 ? Math.round((count / this.totalUsers) * 100) : 0;
        return `${value}: ${percent}%`;
      }
    };

    new Chartist.Pie('#usersPieChart', data, options);
  }

  initBarChart() {
    const data = {
      labels: ['Statistics'],
      series: [
        [this.totalUsers],
        [this.totalReclamations]
      ]
    };

    const options: any = {
      seriesBarDistance: 30,
      axisY: {
        onlyInteger: true
      }
    };

    new Chartist.Bar('#usersRecsBarChart', data, options);
  }
}
