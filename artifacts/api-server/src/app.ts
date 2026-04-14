import express, { type Express } from "express";
import cors from "cors";
import pinoHttp from "pino-http";
import { createProxyMiddleware } from "http-proxy-middleware";
import { logger } from "./lib/logger";

const BACKEND_PORT = process.env["BACKEND_PORT"] ?? "5001";
const BACKEND_URL = `http://127.0.0.1:${BACKEND_PORT}`;

const app: Express = express();

app.use(
  pinoHttp({
    logger,
    serializers: {
      req(req) {
        return {
          id: req.id,
          method: req.method,
          url: req.url?.split("?")[0],
        };
      },
      res(res) {
        return {
          statusCode: res.statusCode,
        };
      },
    },
  }),
);
app.use(cors());

app.use(
  "/",
  createProxyMiddleware({
    target: BACKEND_URL,
    changeOrigin: true,
    on: {
      error: (err, _req, res) => {
        logger.error({ err }, "Proxy error");
        if (res && "status" in res && typeof res.status === "function") {
          (res as express.Response)
            .status(502)
            .json({ error: "Backend unavailable. Please try again." });
        }
      },
    },
  }),
);

export default app;
