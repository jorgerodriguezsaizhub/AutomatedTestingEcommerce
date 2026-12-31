import http from 'k6/http';
import { check, sleep } from 'k6';

// Smoke test: verifies baseline availability and latency (p95 < 200ms, <1% errors) under minimal load.
// Runs on-demand from the portfolio dashboard and daily via GitHub Actions healthcheck.

const BASE_URL = __ENV.BASE_URL || 'http://localhost:8080';

const payload = JSON.stringify({
    userName: 'admin',
    password: '1234'
});
const params = {
    headers: {
        'Content-Type': 'application/json'
    }
};

export const options = {
    vus: 2,
    duration: '15s',
    thresholds: {
        http_req_duration: ['p(95)<200'],
        http_req_failed: ['rate<0.01']
    }
};

export default function () {
    const resGet = http.get(`${BASE_URL}/api/products`);

    const resPost = http.post(`${BASE_URL}/api/login`, payload, params);

    check(resGet, {
        'GET products returns 200': (r) => r.status === 200
    });

    check(resPost, {
        'POST login returns 200': (r) => r.status === 200
    });
    
    sleep(1);
}