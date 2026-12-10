// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

namespace SonnyBIM
{
    /// <summary>
    /// Cái này sẽ xóa warning và không chạy lệnh, chỉ dùng cho AutoJoin
    /// </summary>
    public class WarningResolveFailure : IFailuresPreprocessor
    {
        public List<ElementId> FailingElementIds = new List<ElementId>();
        public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor)
        {
            IList<FailureMessageAccessor> failureMessages
                = failuresAccessor.GetFailureMessages();

            if (failureMessages.Any())
            {
                foreach (FailureMessageAccessor failure in failureMessages)
                {
                    if (failure.GetSeverity() == FailureSeverity.Error)
                        FailingElementIds.AddRange(failure.GetFailingElementIds().ToList());

                    failuresAccessor.ResolveFailure(failure);

                }
                return FailureProcessingResult.ProceedWithCommit;
            }
            else
            {
                return FailureProcessingResult.Continue;
            }
        }
    }
}


