# Frequently Asked Questions - Prepared Answers

## Migration Planning

### Q: "How long will migration take for our application?"

**A:** "It depends on application size and complexity:
- Small apps (1-2 controllers): 2-3 weeks
- Medium apps (5-10 controllers): 5-6 weeks
- Large apps (20+ controllers): 10-12 weeks

The pre-migration assessment (Playbook 01) will give you a more accurate estimate. About 40% of time is configuration/Azure setup, 50% is code migration, and 10% is testing/deployment."

---

### Q: "Can we migrate incrementally, or does it have to be all-at-once?"

**A:** "Both approaches work. For smaller applications, a 'big bang' migration (create new .NET 8 version, test, switch over) is faster. For larger applications, you can run .NET Framework and .NET 8 side-by-side, migrating features incrementally. Some teams run hybrid deployments for 6-12 months during transition."

---

### Q: "What's the business case for modernization?"

**A:** "The primary driver is security - eliminating secrets from source control reduces risk significantly. Secondary benefits include:
- Easier deployments (no configuration file changes)
- Lower operational overhead (Microsoft manages authentication)
- Better compliance (audit trails for all secret access)
- Future-proofing (access to modern cloud features)

For a cost-benefit analysis, consider: migration effort vs. ongoing security risk and maintenance burden of legacy approach."

---

## Technical Questions

### Q: "Do we need to change our database schema?"

**A:** "No! Database schema stays the same. Domain models (like Patient, Order classes) also stay the same. What changes is HOW you connect (Managed Identity instead of passwords) and HOW you query (Entity Framework Core instead of EF6, but both use similar syntax)."

---

### Q: "What if we have third-party libraries that only work with .NET Framework?"

**A:** "Check if newer versions support .NET Standard 2.0+ or .NET 8. Most popular libraries have been updated. If not, you have options:
- Find alternative libraries that support .NET 8
- Run that component separately in .NET Framework
- Contact the vendor about their migration timeline
- In rare cases, rewrite that functionality

The .NET Upgrade Assistant tool can analyze your dependencies and flag incompatibilities."

---

### Q: "Can we keep using SQL Server authentication instead of Managed Identity?"

**A:** "Yes, but you'd still store the password in Key Vault instead of Web.config - much more secure than the legacy approach. However, Managed Identity is recommended because:
- Zero passwords (nothing to steal or rotate)
- Automatic credential management
- Full audit trail
- Zero maintenance

The security and operational benefits make Managed Identity worth the setup effort."

---

### Q: "How do we handle secret rotation without downtime?"

**A:** "Key Vault makes this easy:
1. Update the secret in Key Vault (creates new version)
2. Restart the application (picks up new secret)
3. Verify everything works
4. Done!

The restart is typically a few seconds. For zero-downtime, you can use deployment slots in Azure App Service - update secrets, warm up the slot, then swap."

---

### Q: "What about local development? Do developers need access to production Key Vault?"

**A:** "No! Developers use User Secrets for local development - stored on their machine, never committed to Git. User Secrets have the same structure as Key Vault but are local-only. DefaultAzureCredential automatically uses User Secrets locally and Key Vault in production. Same code, different secret sources."

---

## Azure and Costs

### Q: "What are the Azure costs for this approach?"

**A:** "Key Vault costs are minimal:
- Standard tier: ~$0.03 per 10,000 secret operations
- Plus ~$0.03 per secret per month

For a typical application with 10 secrets and 1 million operations/month, that's about $3-5/month. Managed Identity is free - it's just an identity in Azure AD."

---

### Q: "Do we have to use Azure? Can we use AWS or on-premises?"

**A:** "The modernization patterns (DI, Options, etc.) work anywhere. Secret management specifics would differ:
- Azure: Key Vault + Managed Identity
- AWS: Secrets Manager + IAM roles
- On-premises: HashiCorp Vault or similar

The playbooks are Azure-focused, but the concepts translate. You'd need to adapt the Key Vault and Managed Identity sections."

---

## Migration Strategy

### Q: "Should we rewrite from scratch or migrate existing code?"

**A:** "Migrate existing code. Rewriting from scratch is expensive, risky, and time-consuming. Migration preserves business logic while modernizing infrastructure. The playbooks are designed for migration, not rewrites. Your domain knowledge stays intact."

---

### Q: "What's the minimum .NET version requirement?"

**A:** ".NET 8 is the current Long-Term Support (LTS) version, recommended for production. .NET 6 also works (LTS until Nov 2024). Avoid .NET 7 (Standard Term Support, shorter lifecycle). The playbooks target .NET 8, but .NET 6 is similar."

---

### Q: "Can we modernize configuration without moving to .NET 8?"

**A:** "Partially. You can use Key Vault from .NET Framework with some packages, but you won't get the full benefit of Options pattern, built-in DI, and modern tooling. If you're doing the work anyway, the migration to .NET 8 provides maximum benefit."

---

## Team and Skills

### Q: "What skills do our developers need?"

**A:** "Basic .NET Framework knowledge is sufficient. The new concepts (DI, Options, async/await) are explained in the playbooks. Most developers get comfortable within 1-2 weeks. Azure CLI and basic Azure Portal knowledge helps but isn't required - the playbooks show every command."

---

### Q: "Do we need a dedicated team or can developers do this alongside other work?"

**A:** "Depends on timeline. For focused migration (4-6 weeks), having 2-3 developers full-time is ideal. For longer timelines (3-6 months), developers can work on it part-time alongside feature work. Full-time focus reduces context-switching and completes faster."

---

### Q: "Should we hire consultants or do it ourselves?"

**A:** "With the playbooks, your team can do it. Consultants can accelerate if you need fast completion or lack internal capacity. A hybrid approach works well: consultant mentors your team on first app, team handles subsequent apps independently. This builds internal capability."

---

## Risk and Testing

### Q: "What are the biggest risks during migration?"

**A:** "Main risks and mitigations:
1. **Missing secrets**: Thorough assessment (Playbook 01) identifies all
2. **Integration breakage**: Test external APIs early
3. **Database access issues**: Managed Identity setup is well-documented
4. **Deployment failures**: Test in staging environment first

Following the playbooks in order reduces risk significantly."

---

### Q: "How do we test the migrated application?"

**A:** "Playbook 13 covers comprehensive testing:
- Unit tests for services (with DI, these are easy to mock)
- Integration tests for database and external APIs
- Manual functional testing for UI
- Security testing (verify no secrets in source control)
- Performance testing (memory, response times)

Automated tests from legacy app should still pass - business logic hasn't changed."

---

## Compliance and Security

### Q: "Does this meet our compliance requirements (SOC 2, GDPR, etc.)?"

**A:** "Key Vault provides features compliance frameworks require:
- Encryption at rest and in transit
- Audit logs of all secret access
- RBAC for access control
- Soft delete and purge protection
- Data residency options

Check with your compliance team, but this approach addresses common requirements. The audit trail alone is a significant improvement over Web.config."

---

### Q: "What happens if Azure has an outage?"

**A:** "Key Vault has high SLA (99.99%). Your application loads secrets at startup and caches them in memory, so a Key Vault outage during runtime doesn't affect running applications. Only new starts/restarts would be impacted. Key Vault is a regional service, so multi-region deployments provide additional resilience."

---

## After Migration

### Q: "What ongoing maintenance is required?"

**A:** "Minimal compared to legacy:
- Secret rotation: 90-day schedule (or less frequent with Managed Identity)
- Package updates: Standard .NET package updates
- Monitoring: Same as any application

The Key Vault approach actually reduces maintenance because secret updates don't require code changes or redeployments."

---

### Q: "Can we revert if something goes wrong?"

**A:** "Yes. Keep the legacy application running until confident in the modernized version. During transition:
- Run both versions in parallel (different URLs)
- Test thoroughly in staging
- Phased rollout to production
- Easy rollback if issues arise

Once stable and tested, decommission legacy version."

---

## Questions You Might Not Know

### Q: "How does [specific technical detail] work?"

**A:** "That's a great technical question. I don't have the specific details on that, but let me connect you with our .NET specialist who can provide an in-depth explanation. Would you like me to arrange that?"

---

### Q: "What about [edge case or unusual scenario]?"

**A:** "That's an interesting scenario I haven't encountered. The migration playbooks cover typical cases. For specific edge cases, I recommend:
1. Reviewing Microsoft's documentation on that specific topic
2. Consulting with our .NET team who have deeper technical expertise
3. Testing in a development environment to validate the approach

Would you like me to facilitate a deeper technical discussion on this?"

---

## Closing Responses

**If question relates to playbooks:**
"That's covered in detail in [Playbook XX]. The playbook has step-by-step instructions, code examples, and troubleshooting. Let me point you to that section..."

**If question is about Azure-specific details:**
"That's an Azure configuration question. The playbooks reference Microsoft's documentation for those specifics, and I can help you find the right Azure docs."

**If question is highly technical and beyond scope:**
"That's a very technical question beyond my expertise. Let me connect you with [Name], our .NET architect, who can give you a detailed answer. Your question is noted, and we'll make sure you get a comprehensive response."

---

## Remember

**You don't need to know everything!** Your role is to:
- ✅ Show the security benefits
- ✅ Demonstrate the before/after contrast
- ✅ Point engineers to the playbooks
- ✅ Connect people with specialists for deep technical questions

It's completely fine to say "I don't know, but I'll connect you with someone who does."
