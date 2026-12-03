import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend } from 'k6/metrics';

// Repeatable enterprise-volume load for the paged, cached and task endpoints (Mod 264 / Issue #264).
// Prepare the data with: php artisan scalability:seed-volume --tenant=<id>
// Run: k6 run -e API_BASE_URL=https://localhost:8000 -e TOKEN=<sanctum token> -e TENANT=<tenant id> tests/Load/tenant-scalability.k6.js
// The thresholds are the p95 budgets of config/scalability.php (budgets.classes): read 300 ms, cached 80 ms, report 2500 ms.

const readTime = new Trend('read_duration', true);
const cachedTime = new Trend('cached_duration', true);
const reportTime = new Trend('report_duration', true);

export const options = {
  scenarios: {
    tables: { executor: 'ramping-vus', stages: [{ duration: '30s', target: 20 }, { duration: '1m', target: 50 }, { duration: '20s', target: 0 }], exec: 'tables' },
    dashboard: { executor: 'constant-vus', vus: 10, duration: '1m50s', exec: 'dashboard' },
    exportsStream: { executor: 'constant-arrival-rate', rate: 1, timeUnit: '5s', duration: '1m50s', preAllocatedVUs: 2, exec: 'streamExport' },
  },
  thresholds: {
    read_duration: ['p(95)<300'],
    cached_duration: ['p(95)<80'],
    report_duration: ['p(95)<2500'],
    // 429 is the per-tenant rate limit doing its job; anything else above 400 is an error.
    'http_req_failed{expected_response:true}': ['rate<0.01'],
  },
};

const BASE = __ENV.API_BASE_URL || 'https://localhost:8000';
const params = {
  headers: { Authorization: `Bearer ${__ENV.TOKEN}`, 'X-Tenant-Id': __ENV.TENANT, Accept: 'application/json' },
  responseCallback: http.expectedStatuses({ min: 200, max: 399 }, 429),
};

export function tables() {
  const page = Math.floor(Math.random() * 100) + 1;
  const offset = http.get(`${BASE}/api/v1/platform/data/contacts?per_page=50&page=${page}&sort=company_name&direction=asc`, params);
  readTime.add(offset.timings.duration);
  check(offset, { 'offset page ok': (r) => r.status === 200 || r.status === 429 });

  const cursor = http.get(`${BASE}/api/v1/platform/data/contacts?per_page=50&pagination=cursor`, params);
  readTime.add(cursor.timings.duration);

  const search = http.get(`${BASE}/api/v1/platform/data/products?search=seed%20volume%20product%20${page}&per_page=25`, params);
  readTime.add(search.timings.duration);
  sleep(1);
}

export function dashboard() {
  const kpis = http.get(`${BASE}/api/v1/platform/dashboard-kpis`, params);
  cachedTime.add(kpis.timings.duration);
  const limits = http.get(`${BASE}/api/v1/platform/limits`, params);
  cachedTime.add(limits.timings.duration);
  sleep(1);
}

export function streamExport() {
  // The synchronous stream must answer its first bytes quickly and keep the server memory flat.
  const res = http.get(`${BASE}/api/v1/platform/data/products/stream?format=ndjson`, params);
  reportTime.add(res.timings.duration);
  check(res, { 'stream ok': (r) => r.status === 200 || r.status === 422 || r.status === 429 });
}
